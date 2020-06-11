using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Base;
using LeadManagement.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LeadManagement.sso
{
	/// <summary>
	/// Summary description for SAMLHandler
	/// </summary>
	public class SamlHandler : BaseHttpTaskAsyncHandler
	{
		public IServiceProviderBL ServiceProviderBL { get; set; }

		public IIdentityProviderLoggerBL IdentityProviderLoggerBL { get; set; }

		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		/// <summary>
		/// When overridden in a derived class, provides code that handles a synchronous task.
		/// </summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			// The process does the following:
			//	1. process the SAMLResponse submitted from the IdentityProvider (which also validates that the SAMLResponse is signed, and that the signature is trusted)
			//	2. validates the SAMLAssertion in the SAMLResponse to ensure that it is meant for this application, and that the assertion is valid (not expired, and not sent ahead of validity time)
			//	3. retrieves the corresponding IdAppUser for the SAMLAssertion subject and validates that it exists for the IdentityProvider configuration associated to the entity sending the SAMLResponse
			//	4. logs in the user with the retrieved IdAppUser
			//	5. redirects the user to the landing page

			var rawSamlResponse = context.Request.Form["SAMLResponse"];
			string samlResponseString = null;

			try
			{
				samlResponseString = Encoding.UTF8.GetString(Convert.FromBase64String(rawSamlResponse));

				ExceptionLogger.LogInfo(new CRMException($"SAML ServiceProvider SSO Process. SAML Response: {samlResponseString}"));

				// parse saml response
				await ServiceProviderBL.ParseSamlResponseAsync(samlResponseString);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"SAML ServiceProvider SSO Process Error. SAML Response: {samlResponseString}", ex));
				await RenderPageAsync(context, new Dictionary<string, object> { { "error", "Invalid SAML request." } }, ViewName.SSO);
				return;
			}

			try
			{
				// validate assertion
				ServiceProviderBL.ValidateSaml2Assertion();
			}
			catch (Microsoft.IdentityModel.Tokens.SecurityTokenValidationException ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"SAML ServiceProvider SSO Process Error. SAML Response: {samlResponseString}", ex));
				await RenderPageAsync(context, new Dictionary<string, object> { { "error", "Authentication request invalid." }, { "ssoRedirectUrl", ServiceProviderBL.IdentityProvider.SSOHttpRedirectBinding } }, ViewName.SSO);
				return;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"SAML ServiceProvider SSO Process Error. SAML Response: {samlResponseString}", ex));
				await RenderPageAsync(context, new Dictionary<string, object> { { "error", "Authentication request invalid." } }, ViewName.SSO);
				return;
			}

			try
			{
				// get id app user for the requested user
				var assertionSubject = ServiceProviderBL.GetSaml2AssertionSubject();
				var idAppUser = await ServiceProviderBL.GetIdAppUserFromAssertionSubjectAsync(assertionSubject);
				if (idAppUser == 0)
				{
					throw new Exception(
						$"User with SAML subject \"{assertionSubject}\" not found for identity provider {ServiceProviderBL.IdentityProvider.IdIdentityProvider}");
				}

				var accountBL = Container.Resolve<IAccountBL>();

				// get corresponding user from DB
				var applicationUser = await accountBL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);
				if (applicationUser == null)
				{
					throw new Exception($"User with IdAppUser {idAppUser} could not be loaded from database.");
				}

				// sign in user and redirect to landing page
				AuthenticationManager.SignInUser(applicationUser);
				await IdentityProviderLoggerBL.LogLoginRequest(idAppUser, ServiceProviderBL.IdentityProvider.IdIdentityProvider);
				context.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("SAML ServiceProvider SSO Process Error", ex));
				await RenderPageAsync(context, new Dictionary<string, object> { { "error", "Invalid user or user is not authorized." }, { "ssoRedirectUrl", ServiceProviderBL.IdentityProvider.SSOHttpRedirectBinding } }, ViewName.SSO);
			}
		}
	}
}