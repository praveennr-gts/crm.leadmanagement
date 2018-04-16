using System;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.ModuleContainer;
using System.Collections.Generic;
using System.Text;
using LeadManagement.Utilities;
using Newtonsoft.Json;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.sso
{
	/// <summary>
	/// Summary description for SAMLHandler
	/// </summary>
	public class SamlHandler : HttpTaskAsyncHandler
	{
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
			//	5. redirects the user to the landing apge

			var rawSamlResponse = context.Request.Form["SAMLResponse"];
			var samlResponseString = Encoding.UTF8.GetString(Convert.FromBase64String(rawSamlResponse));
			var serviceProviderBL = Container.Resolve<IServiceProviderBL>();

			try
			{
				// parse saml response
				await serviceProviderBL.ParseSamlResponseAsync(samlResponseString);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("SAML ServiceProvider SSO Process Error. SAML Response: {0}", samlResponseString), ex));
				await RenderSingleSignOnPageAsync(context, new Dictionary<string, string>() { { "error", "Invalid SAML request." } });
				return;
			}

			try
			{
				// validate assertion
				serviceProviderBL.ValidateSaml2Assertion();
			}
			catch (Microsoft.IdentityModel.Tokens.SecurityTokenValidationException ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("SAML ServiceProvider SSO Process Error. SAML Response: {0}", samlResponseString), ex));
				await RenderSingleSignOnPageAsync(context, new Dictionary<string, string>() { { "error", "Authentication request invalid." }, { "ssoRedirectUrl", serviceProviderBL.IdentityProvider.SSOHttpRedirectBinding } });
				return;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("SAML ServiceProvider SSO Process Error. SAML Response: {0}", samlResponseString), ex));
				await RenderSingleSignOnPageAsync(context, new Dictionary<string, string>() { { "error", "Authentication request invalid." } });
				return;
			}

			try
			{
				// get id app user for the requested user
				var assertionSubject = serviceProviderBL.GetSaml2AssertionSubject();
				var idAppUser = await serviceProviderBL.GetIdAppUserFromAssertionSubjectAsync(assertionSubject);
				if (idAppUser == 0)
				{
					throw new Exception(string.Format("User with SAML subject \"{0}\" not found for identity provider {1}", assertionSubject, serviceProviderBL.IdentityProvider.IdIdentityProvider));
				}

				var accountBL = Container.Resolve<IAccountBL>();

				// get corresponding user from DB
				var applicationUser = await accountBL.GetApplicationUserInfoByIdAppUserAsync(idAppUser);
				if (applicationUser == null)
				{
					throw new Exception(string.Format("User with IdAppUser {0} could not be loaded from database.", idAppUser));
				}

				// sign in user and redirect to landing page
				AuthenticationManager.SignInUser(applicationUser);
				context.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("SAML ServiceProvider SSO Process Error", ex));
				await RenderSingleSignOnPageAsync(context, new Dictionary<string, string>() { { "error", "Invalid user or user is not authorized." }, { "ssoRedirectUrl", serviceProviderBL.IdentityProvider.SSOHttpRedirectBinding } });
			}
		}

		/// <summary>
		/// Helper method to render the single sign on page
		/// </summary>
		/// <param name="context"></param>
		/// <param name="renderData"></param>
		/// <returns></returns>
		private async Task RenderSingleSignOnPageAsync(HttpContext context, IDictionary<string, string> renderData) 
		{
			var currentSiteSettings = SiteSettings.Current;

			var template = "~/includes/templates/index.txt";
			var view = "ssoview";
			var version = LeadManagementHelper.GetRefreshVersion(context.Cache);

			// add view to the render information
			renderData.Add("view", view);

			context.Response.Write(await ProcessTemplate(template, new Dictionary<string, string>
				{
					{ "options", JsonConvert.SerializeObject(renderData) },
					{ "version", version },
					{ "theme", currentSiteSettings.Theme },
					{ "title", currentSiteSettings.Name },
					{ "title_as_string", JsonConvert.SerializeObject(currentSiteSettings.Name, Formatting.None) },
					{ "favicon", currentSiteSettings.FavIconUrl },
					{ "idWebsite", currentSiteSettings.IdWebsite.ToString() }
				})
			);

			// stop context processing
			context.Response.End();
		}

		/// <summary>
		/// Helper method to process a mustache template using Nustache.
		/// </summary>
		/// <param name="relativeTemplatePath">Relative path to the template.</param>
		/// <param name="data"></param>
		/// <returns>The contents of the rendered template through Nustache.</returns>
		private async Task<string> ProcessTemplate(string relativeTemplatePath, object data)
		{
			// get the template contents
			var templateContents = await ResourcesHandler.GetResourceFile(System.Web.Hosting.HostingEnvironment.MapPath(relativeTemplatePath));

			// transform it using Nustache
			return Nustache.Core.Render.StringToString(templateContents, data);
		}
	}
}