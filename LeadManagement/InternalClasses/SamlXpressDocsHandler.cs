using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using System.Xml.Serialization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using Microsoft.IdentityModel.Tokens;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Gabriels.CRM.BusinessLayer.Entities.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;

namespace LeadManagement.InternalClasses
{
    public class SamlXpressDocsHandler : HttpTaskAsyncHandler, IReadOnlySessionState
    {
		public IXpressDocsServiceProviderBL XpressDocsServiceProviderBL { get; set; }
		public IXpressDocsPrintProviderBL XpressDocsPrintProviderBL { get; set; }

		#region SamlXpressDocsHandler Members

		/// <summary>When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.</summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable
        {
            get { return true; }
        }

        /// <summary>
        /// When overridden in a derived class, provides code that handles a synchronous task.
        /// </summary>
        /// <param name="context">The HTTP context.</param>
        /// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
        public override void ProcessRequest(HttpContext context)
        {
            throw new NotImplementedException();
        }

	    /// <summary>When overridden in a derived class, provides code that handles an asynchronous task.</summary>
	    /// <returns>The asynchronous task.</returns>
	    /// <param name="context">The HTTP context.</param>
	    public override async Task ProcessRequestAsync(HttpContext context)
        {
		    try
		    {
				// check if the current user is authenticated
			    var curLoginUser = AuthenticationManager.CurrentUser;
			    if (curLoginUser == null)
			    {
				    throw new AuthenticationException("User is not authenticated");
			    }
				
				// TODO: remove before commit
			    curLoginUser.CurrentContext = 1038;

				// get the SAML details
				var relayState = context.Request.Form["RelayState"];
			    var rawSamlRequest = context.Request.Form["SAMLRequest"];
			    if (string.IsNullOrEmpty(rawSamlRequest))
			    {
				    throw new ArgumentException("Empty SAML request received.");
			    }

			    // decode saml request
			    var samlRequest = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(rawSamlRequest));

			    // deserialize the request into an authentication request type
			    var samlAuthenticationRequest = (AuthnRequestType)new XmlSerializer(typeof(AuthnRequestType)).Deserialize(new StringReader(samlRequest));

				// get the xpressdocs provider associated with the issue id
				var xpressDocsProvider = await XpressDocsServiceProviderBL.GetServiceProviderByIssuerIdAsync(samlAuthenticationRequest.Issuer.Value);
			    if (xpressDocsProvider == null)
			    {
					throw new SecurityTokenInvalidIssuerException("Cannot find XpressDocs service provider configuration.");
				}

				// get the SSO session id
			    var sessionId = await XpressDocsServiceProviderBL.GetSessionIdForAuthenticationRequest(xpressDocsProvider, curLoginUser, samlAuthenticationRequest, relayState);



				// get the issue configuration
				var xpressDocsPrintProviderBL = await XpressDocsPrintProviderBL.GetXpressDocsPrintProviderAsync(curLoginUser.Website.IdWebsite);
				if (xpressDocsPrintProviderBL == null)
				{
					throw new SecurityTokenInvalidIssuerException("Cannot find print provider configuration.");
				}

				// get the print order details
				var printOrderDetailsXml = BuildPrintOrderDetailsXml(sessionId);

				// post to the print order API and get result
				var orderApiCallResponseString = await GetPostResponseContentsAsync(xpressDocsPrintProviderBL.PrintApiEndpointUri, printOrderDetailsXml);

				// deserialize response
			    var orderApiCallResponse = (XpressDocsPrintOrderApiResult)new XmlSerializer(typeof(XpressDocsPrintOrderApiResult)).Deserialize(new StringReader(orderApiCallResponseString));

				// there was an error, so handle it
				if (!orderApiCallResponse.Status.Equals("success", StringComparison.InvariantCultureIgnoreCase))
				{
					context.Response.Write(orderApiCallResponseString);
					return;
				}

				context.Response.Redirect(orderApiCallResponse.RedirectUrl, true);
			}
			catch (AuthenticationException)
		    {
				context.Response.Redirect(AuthenticationManager.DefaultLoginPage);
			}
			catch (Exception ex)
            {
				ExceptionLogger.LogException(new CRMException("SamlXpressDocsHandler try/catch block request", ex));
			}
		}

		
		private static string BuildPrintOrderDetailsXml(string sessionId)
	    {
			// build the post order data
			return @"<?xml version=""1.0"" encoding=""UTF-8""?> 
						<order> 
							<sessionid>" + sessionId + @"</sessionid> 
							<externalOrderId>RL1234</externalOrderId > 
							<productid>SMPC</productid>
							<templatekey>tri_broch_ship</templatekey>
							<pdfUrl>http://unec.edu.az/application/uploads/2014/12/pdf-sample.pdf</pdfUrl> 
						</order>";
		}

		private static async Task<string> GetPostResponseContentsAsync(string assertionConsumerServiceUrl, string postData = null)
        {
			// set SSL handling for requests 
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

			using (var client = new HttpClient())
			{
				HttpContent postContent = null;

				if (!string.IsNullOrEmpty(postData))
				{
					postContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(postData));
					postContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
				}

				return await (await client.PostAsync(assertionConsumerServiceUrl, postContent)).Content.ReadAsStringAsync();
			}
        }

		#endregion
	}
}


