using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;
using LeadManagement.Base;

namespace LeadManagement.InternalClasses
{
    public class SamlDotloopHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
    {
	    #region SamlDotloopHandler Members

	    /// <summary>When overridden in a derived class, provides code that handles an asynchronous task.</summary>
	    /// <returns>The asynchronous task.</returns>
	    /// <param name="context">The HTTP context.</param>
	    public override async Task ProcessRequestAsync(HttpContext context)
        {
			await base.ProcessRequestAsync(context);
		
		    try
		    {

				const String certificate = @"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";

				var signingCert = new X509Certificate2(Convert.FromBase64String(certificate), "Gabriels1250");
				var samlResponseString = SAML20Assertion.CreateSAML20Response(
											"http://dotloop-sso.crm.gabriels.net/saml/dotloop", 
											10, 
											"https://stage-dotloop.com", 
											"tbolan@joycerealty", 
											"https://stage-dotloop.com/my/saml/SSO/alias/dlSamlAlias", 
											new Dictionary<string, string>(), 
											signingCert);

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
				ExceptionLogger.LogException(new CRMException("SamlDotloopHandler try/catch block request", ex));
			}
		}

		#endregion
	}
}


