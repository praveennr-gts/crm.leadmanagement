using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using System.Xml.Serialization;
using Gabriels.CRM.BusinessLayer.ContextDataProvider;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using Microsoft.IdentityModel.Tokens;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using Gabriels.CRM.BusinessLayer.Entities.Saml.Dotloop;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.Saml.Dotloop;
using Gabriels.CRM.BusinessLayer.Serialization;
using LeadManagement.Base;
using LeadManagement.Utilities;

namespace LeadManagement.InternalClasses
{
    public class SamlDotloopHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
    {
		public IDotloopServiceProviderBL DotloopServiceProviderBL { get; set; }
		public IHttpRequestor HttpRequestor { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }
	    public IXmlSerializerBL XMLSerializerBL { get; set; }


	    #region SamlDotloopHandler Members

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

				// <param name="inResponseTo"></param>
				// <param name="issuer">Identity Provider - Used to match the certificate for verifying Response signing</param>
				// <param name="assertionExpirationMinutes">Assertion lifetime</param>
				// <param name="audience"></param>
				// <param name="subject"></param>
				// <param name="destination"></param>
				// <param name="attributes">Dictionary of attributes to send through for user SSO</param>
				//var samlResponseString = SAML20Assertion.CreateSAML20Response("", "http://dotloop-sso.crm.gabriels.net/saml/dotloop", 10, "https://stage-dotloop.com", "tbolan@joycerealty", "https://stage-dotloop.com/my/saml/SSO/alias/dlSamlAlias", new Dictionary<string, string>());

				// <param name="issuer">Identity Provider - Used to match the certificate for verifying Response signing</param>
				// <param name="assertionExpirationMinutes">Assertion lifetime</param>
				// <param name="audience"></param>
				// <param name="subject"></param>
				// <param name="recipient"></param>
				// <param name="attributes">Dictionary of attributes to send through for user SSO</param>
				// <param name="signingCert">X509 Certificate used to sign Assertion</param>

				String CertPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels.cert.pfx");
                ExceptionLogger.LogException(new CRMException("[CERTIFICATE PATH]" + CertPath));

                X509Certificate2 SigningCert = new X509Certificate2(CertPath, "irina");
				var samlResponseString = SAML20Assertion.CreateSAML20Response("http://dotloop-sso.crm.gabriels.net/saml/dotloop", 10, "https://stage-dotloop.com", "tbolan@joycerealty", "https://stage-dotloop.com/my/saml/SSO/alias/dlSamlAlias", new Dictionary<string, string>(), SigningCert);

				context.Response.Write(String.Format(@"
					<html>
						<head></head>
						<body>
							<form id=""samlForm"" action=""https://stage-dotloop.com/my/saml/SSO/alias/dlSamlAlias"">
								<input type=""hidden"" value=""{0}"" name=""SAMLResponse"" />
							</form>

							<script>
								document.getElementById(""samlForm"").submit();
							</script>
						</body>
					</html>
				
				", samlResponseString));

				context.Response.Flush();
				context.Response.End();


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


