using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Reflection;
using Gabriels.CRM.LeadManagement;
using Newtonsoft.Json;

namespace LeadManagement.Base
{
	public abstract class BaseHttpTaskAsyncHandler : HttpTaskAsyncHandler
	{
		public IAuthorizationAttributeValidatorFactory authorizationAttributeValidatorFactory { get; set; }

		public IReflector Reflector { get; set; }

		public IWebsiteSettingsBL WebsiteSettingsBL { get; set; }

		public SiteSettings CurrentSiteSettings
		{
			get
			{
				return WebsiteSettingsBL.GetWebsiteSettings();
			}
		}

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

#pragma warning disable 1998
		public override async Task ProcessRequestAsync(HttpContext context)
#pragma warning restore 1998
		{
			var attributes = Reflector.GetAttributes<AuthorizeAttribute>(GetType());

			authorizationAttributeValidatorFactory.AuthenticationAttributeValidator.Validate(attributes);
		}

				/// <summary>
		/// Helper method to render the single sign on page
		/// </summary>
		/// <param name="context"></param>
		/// <param name="renderData"></param>
		/// <returns></returns>
		protected async Task RenderPageAsync(HttpContext context, IDictionary<string, object> renderData, string view) 
		{
			var currentSiteSettings = CurrentSiteSettings;

			var template = "~/includes/templates/index.txt";
			var version = LeadManagementHelper.GetRefreshVersion(context.Cache);

			// add view to the render information
			renderData["view"] = view;

			context.Response.Write(await ProcessTemplate(template, new Dictionary<string, object>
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
		private static async Task<string> ProcessTemplate(string relativeTemplatePath, object data)
		{
			// get the template contents
			var templateContents = await ResourcesHandler.GetResourceFile(System.Web.Hosting.HostingEnvironment.MapPath(relativeTemplatePath));

			// transform it using Nustache
			return Nustache.Core.Render.StringToString(templateContents, data);
		}
	}
}