using System;
using System.Collections.Generic;
using System.IO;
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
using Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.PrintProviders.XpressDocs;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Serialization;
using Gabriels.CRM.Common.ContextDataProvider;
using LeadManagement.Base;
using LeadManagement.Utilities;

namespace LeadManagement.InternalClasses
{
    public class SamlXpressDocsHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
    {
		public IXpressDocsServiceProviderBL XpressDocsServiceProviderBL { get; set; }
		public IXpressDocsPrintProviderBL XpressDocsPrintProviderBL { get; set; }
		public IHttpRequestor HttpRequestor { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }
	    public IXmlSerializerBL XMLSerializerBL { get; set; }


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
			await base.ProcessRequestAsync(context);
		
		    try
		    {
				// check if the current user is authenticated
			    var curLoginUser = AuthenticationManager.CurrentUser;
			    if (curLoginUser == null)
			    {
				    throw new AuthenticationException("User is not authenticated");
			    }
				
				// get the SAML details
				var relayState = context.Request.Form["RelayState"];
			    var rawSamlRequest = context.Request.Form["SAMLRequest"];
			    if (string.IsNullOrEmpty(rawSamlRequest))
			    {
				    throw new NotSupportedException("Empty SAML request received.");
			    }

			    // decode saml request
			    var samlRequest = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(rawSamlRequest));
				ExceptionLogger.LogInfo(new SamlException($"SAMLRequest={samlRequest}&RelayState={relayState}"));

			    // deserialize the request into an authentication request type
			    var samlAuthenticationRequest = (AuthnRequestType)new XmlSerializer(typeof(AuthnRequestType)).Deserialize(new StringReader(samlRequest));

				// get the xpressdocs provider associated with the issue id
				var xpressDocsProvider = await XpressDocsServiceProviderBL.GetServiceProviderByIssuerIdAsync(samlAuthenticationRequest.Issuer.Value);
			    if (xpressDocsProvider == null)
			    {
					throw new SecurityTokenInvalidIssuerException("Cannot find XpressDocs service provider configuration.");
				}

				// get the SSO session id
			    var sessionId = await XpressDocsServiceProviderBL.GetSessionIdForAuthenticationRequestAsync(xpressDocsProvider, curLoginUser, samlAuthenticationRequest, relayState);
				
				// get the issue configuration
				var xpressDocsPrintProviderBL = await XpressDocsPrintProviderBL.GetXpressDocsPrintProviderAsync(curLoginUser.Website.IdWebsite);
				if (xpressDocsPrintProviderBL == null)
				{
					throw new SecurityTokenInvalidIssuerException("Cannot find print provider configuration.");
				}

				ExceptionLogger.LogInfo(new CRMException(string.Format("InitiateXpressDocsPrintOrder3: {0} {1} {2}", DynamicDataProviderFactory.SessionDataProvider.PdfUrl, DynamicDataProviderFactory.SessionDataProvider.ProductId, DynamicDataProviderFactory.SessionDataProvider.TemplateKey)));
				
				// get the print order details
				var order = new XpressDocsPrintOrder
			    {
				    Sessionid = sessionId,
					ExternalOrderId = Guid.NewGuid().ToString(),
					Productid = DynamicDataProviderFactory.SessionDataProvider.ProductId,
					Templatekey = DynamicDataProviderFactory.SessionDataProvider.TemplateKey,
					PdfUrl = DynamicDataProviderFactory.SessionDataProvider.PdfUrl

			    };

				var printOrderDetailsXml = XMLSerializerBL.Serialize(order);
				ExceptionLogger.LogInfo(new SamlException(string.Format("Print order request: {0}", printOrderDetailsXml)));
				// post to the print order API and get result
				var orderApiCallResponseString = await HttpRequestor.GetPostResponseContentsAsync(xpressDocsPrintProviderBL.PrintApiEndpointUri, printOrderDetailsXml);
				ExceptionLogger.LogInfo(new SamlException(string.Format("Print order response: {0}", orderApiCallResponseString)));

				// deserialize response
			    var orderApiCallResponse = (XpressDocsPrintOrderApiResult)new XmlSerializer(typeof(XpressDocsPrintOrderApiResult)).Deserialize(new StringReader(orderApiCallResponseString));

				// there was an error, so handle it
				if (!orderApiCallResponse.Status.Equals("success", StringComparison.InvariantCultureIgnoreCase))
				{
					await RenderPageAsync(context, new Dictionary<string, object> { { "error", orderApiCallResponseString } }, ViewName.SSO);
					return;
				}

				context.Response.Redirect(HttpUtility.UrlDecode(orderApiCallResponse.RedirectUrl), true);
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

		#endregion
	}
}


