using System;
using System.Web;
using System.IO;
using System.Web.SessionState;
using Gabriels.CRM.Common.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement.SAML;
using System.Net;
using System.Security.Authentication;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Gabriels.CRM.LeadManagement.SAML.Schema;
using Microsoft.IdentityModel.Tokens;

namespace Gabriels.CRM.LeadManagement
{
    public class SamlXpressDocsHandler : HttpTaskAsyncHandler, IReadOnlySessionState
    {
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

				// get the issue configuration
			    var ssoConfig = UserController.GetXpressDocsSSOConfigurationByIssuer(samlAuthenticationRequest.Issuer.Value);
			    if (ssoConfig == null)
			    {
				    throw new SecurityTokenInvalidIssuerException("Cannot find issuer configuration.");
			    }

			    var samlResponse = BuildSamlResponse(samlAuthenticationRequest);
			    var postData = string.Format("SAMLResponse={0}&RelayState={1}", HttpUtility.UrlEncode(samlResponse), relayState);

				// get the contents returned from the saml authentication response returned to the service provider
			    var responseAsString = await GetResponseContentsAsync(samlAuthenticationRequest.AssertionConsumerServiceURL, postData);
			    var sessionIdMatch = new Regex("name=\"rl_xd_session\" value=\"(?<sessionid>.+?)\"").Match(responseAsString);
				// check if the session was found in the response
			    if (!sessionIdMatch.Success || !sessionIdMatch.Groups["sessionid"].Success || string.IsNullOrEmpty(sessionIdMatch.Groups["sessionid"].Value))
			    {
					throw new SecurityTokenValidationException("No session id found in the SSO response.");
			    }

				// get the print order details
			    var printOrderDetailsXml = BuildPrintOrderDetailsXml(sessionIdMatch.Groups["sessionid"].Value);

				// post to the print order API and get result
				var orderApiCallResponseString = await GetResponseContentsAsync((string)ssoConfig["XpressDocsOrderPrintUrlTemplate"], printOrderDetailsXml);

				// expected XML looks like:
				// <result>
				//	<orderid>7599809</orderid>
				//	<externalOrderId>RL1234</externalOrderId>
				//	<redirectUrl>http%3A%2F%2Fwww.stage.xpressdocs.com%2Fnext%2Fdistribution.php%3Fid_order%3D7599809%26uuid%3Dafe3abe5146207eec4892e9c382b4c48d46f49a4</redirectUrl>
				//	<status>SUCCESS</status>
				//	<code/>
				//	<message/>
				//	<severity/>
				// </result>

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

		[XmlRoot(ElementName = "result")]
	    public class XpressDocsPrintOrderApiResult
		{
			[XmlElement(ElementName = "orderid")]
			public string OrderId;

			[XmlElement(ElementName = "externalOrderId")]
			public string ExternalOrderId;

			[XmlElement(ElementName = "redirectUrl")]
			public string RedirectUrl;

			[XmlElement(ElementName = "status")]
			public string Status;

			[XmlElement(ElementName = "code")]
			public string Code;

			[XmlElement(ElementName = "message")]
			public string Message;

			[XmlElement(ElementName = "severity")]
			public string Severity;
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

		private static async Task<string> GetResponseContentsAsync(string assertionConsumerServiceUrl, string postData = null)
        {
            try
            {
				// set SSL handling for requests 
				ServicePointManager.Expect100Continue = true;
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

				// initialize an HttpWebRequest for the requested URL
				var webRequest = (HttpWebRequest)WebRequest.Create(assertionConsumerServiceUrl);
                webRequest.CookieContainer = new CookieContainer();
                webRequest.Method = "POST";
                
                if (!string.IsNullOrEmpty(postData))
                {
                    var data = System.Text.Encoding.UTF8.GetBytes(postData);
                    webRequest.ContentType = "application/x-www-form-urlencoded";
                    webRequest.ContentLength = postData.Length;

                    using (var stream = await webRequest.GetRequestStreamAsync())
                    {
                        stream.Write(data, 0, data.Length);
                    }
                }

                using (var wresponse = await webRequest.GetResponseAsync())
                {
                    var response = (HttpWebResponse)wresponse;

                    using (var responseStream = response.GetResponseStream())
                    {                        
						if (responseStream != null)
							return await new StreamReader(responseStream).ReadToEndAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("GetURLContentsAsync", ex));
            }

	        return null;
        }

        private static string BuildSamlResponse(AuthnRequestType samlAuthenticationRequest)
        {
	        var currentUser = AuthenticationManager.CurrentUser;

	        // usp_Utility_GetSSOMetaDataByAuthenticationToken

            var userId = "DE\\gbitici";
            var emailAddress = "gentiana.bitici@elliman.com";
            var officeId = "50";
            var role = "Agent";

	        var attributes = new Dictionary<string, string>
	        {
		        { "UserID", userId },
		        { "EmailAddress", emailAddress },
		        { "OfficeId", officeId },
		        { "Role", role }
	        };

			//attributes.Add("FirstName", "Gentiana");                      //required for new user
			//attributes.Add("LastName", "Bitici");                         //required for new user
			//attributes.Add("OfficeName", curLoginUser.AppUserName);       //required for new user
			//attributes.Add("OfficeAddress1", curLoginUser.AppUserName);   //required for new user
			//attributes.Add("OfficeAddress2", curLoginUser.AppUserName);   //required for new user
			//attributes.Add("OfficeCity", curLoginUser.AppUserName);       //required for new user
			//attributes.Add("OfficeState", curLoginUser.AppUserName);      //required for new user
			//attributes.Add("OfficeZip", curLoginUser.AppUserName);        //required for new user
			//attributes.Add("OfficePhone", curLoginUser.AppUserName);      //required for new user

			return SAML20Assertion.CreateSAML20Response(samlAuthenticationRequest.ID, samlAuthenticationRequest.Issuer.Value, 5, string.Empty, userId, samlAuthenticationRequest.AssertionConsumerServiceURL, attributes);
		}

		#endregion
	}
}


