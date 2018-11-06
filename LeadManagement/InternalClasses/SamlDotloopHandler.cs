using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Saml.Dotloop;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using LeadManagement.Base;
using Microsoft.IdentityModel.Tokens;

namespace LeadManagement.InternalClasses
{
    public class SamlDotloopHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
    {
		public IDotloopServiceProviderBL DotloopServiceProviderBL { get; set; }

	    #region SamlDotloopHandler Members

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

				// get the xpressdocs provider associated with the issue id
				var dotloopServiceProvider = await DotloopServiceProviderBL.GetServiceProviderByIdWebsiteAsync(curLoginUser.Website.IdWebsite);
				if (dotloopServiceProvider == null)
				{
					throw new SecurityTokenInvalidIssuerException("Cannot find Dotloop service provider configuration.");
				}

				var decryptCert = StringCipher.Decrypt(dotloopServiceProvider.Certificate, dotloopServiceProvider.CertificatePassword);

				var signingCert = new X509Certificate2(Convert.FromBase64String(decryptCert), dotloopServiceProvider.CertificatePassword);

				var samlResponseString = SAML20Assertion.CreateSAML20Response(
											dotloopServiceProvider.Issuer,
											dotloopServiceProvider.AssertionExpirationMinutes,
											dotloopServiceProvider.Audience,
											curLoginUser.Email,
											dotloopServiceProvider.Recipient,
											new Dictionary<string, string>{{"Name", "UserExists"}}, 
											signingCert);

				context.Response.Write(String.Format(@"
					<html>
						<head></head>
						<body>
							<form id=""samlForm"" action=""{0}"" method=""POST"">
								<input type=""hidden"" value=""{1}"" name=""SAMLResponse"" />
							</form>

							<script>
								document.getElementById(""samlForm"").submit();
							</script>
						</body>
					</html>
				
				", dotloopServiceProvider.Recipient, samlResponseString));

				context.Response.Flush();
				context.Response.End();


			}
			catch (AuthenticationException)
		    {
				context.Response.Redirect(AuthenticationManager.DefaultLoginPage);
			}
			catch (Exception ex)
            {
				ExceptionLogger.LogException(new CRMException("SamlDotloopHandler try/catch block request", ex));
			}
		}

		#endregion
	}
}


