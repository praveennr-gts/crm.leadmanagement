using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using LeadManagement.ajax;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
    /// <summary>
    /// Summary description for BrokerWebsiteNavigationHandler
    /// </summary>
    public class BrokerWebsiteNavigationHandler :AjaxHandler, IReadOnlySessionState
    {
        private const string GetNavigation = "getNavigation";
        private const string SaveNavigation = "saveNavigation";

        private const string GetCustomPage = "getCustomPage";
        private const string SaveCustomPage = "saveCustomPage";
        private const string RemoveCustomPage = "removeCustomPage";

        private const string GetCustomPageMeta = "getCustomPageMeta";
        private const string SetCustomPageMeta = "setCustomPageMeta";

        public IBrokerWebsiteNavigationBL BrokerWebsiteNavigationBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            switch (action)
			{
				case GetNavigation:
				{
					var currentPages = await BrokerWebsiteNavigationBL.GetNavigationAsync();

					return new ProcessActionResult
					{
						Status = !string.IsNullOrWhiteSpace(currentPages),
						Data = !string.IsNullOrWhiteSpace(currentPages)
							? new { currentPages }
							: null,
						Message = !string.IsNullOrWhiteSpace(currentPages)
							? string.Empty
							: "The navigation retrieval, with its current pages, was not successful. Please try again or contact support."
					};
				}

				case SaveNavigation:
				{
					var currentPages = ActionParameters.GetString("currentPages");
					if (string.IsNullOrWhiteSpace(currentPages))
					{
						return new ProcessActionResult()
						{
							Status = false,
							Message =
								"The currentPages object provided is not valid. Please try again or contact support."
						};
					}

					var response = await BrokerWebsiteNavigationBL.SaveNavigationAsync(currentPages);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The currentPages provided couldn't be save correctly. Please try again or contact support."
					};
				}

				case GetCustomPage:
				{
					var pageId = ActionParameters.GetIntOrNull("pageId");
					var customPages = (await BrokerWebsiteNavigationBL.GetCustomPageAsync(pageId)).ToList();

					var vendorPages = (await BrokerWebsiteNavigationBL.GetVendorPagesAsync()).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							CustomPages = customPages,
							VendorPages = vendorPages
						},
						Message = customPages.Any()
							? string.Empty
							: "The custom pages retrieval was empty. If this was not expected, please try again or contact support."
					};
				}
				
				case SaveCustomPage:
				{
					var customPage = (CustomPage)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("CustomPage", "null"), typeof(CustomPage)) ?? new CustomPage();

					var withResponse = ActionParameters.GetBoolOrNull("withResponse") ?? false;

					if (withResponse)
					{
						var result = await BrokerWebsiteNavigationBL.SaveCustomPageWithResponseAsync(customPage);
						return new ProcessActionResult
						{
							Status = true, Data = new { CustomPages = result }
						};
					}

					var response = await BrokerWebsiteNavigationBL.SaveCustomPageAsync(customPage);
					return new ProcessActionResult
					{
						Status = true,
						Message = response
							? string.Empty
							: "Custom page saving was unsuccessful! Please try again or contact support."
					};
				}
				
				case RemoveCustomPage:
				{
					var pageId = ActionParameters.GetInt("pageId");

					var response = await BrokerWebsiteNavigationBL.RemoveCustomPageAsync(pageId);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Custom Page removal was unsuccessful! Please try again or contact support."
					};
				}

				case GetCustomPageMeta:
				{
					var pageId = ActionParameters.GetInt("pageId");
					var customPageMeta = await BrokerWebsiteNavigationBL.GetCustomPageMetaAsync(pageId);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							CustomPageMeta = customPageMeta,
						},
						Message = !string.IsNullOrWhiteSpace(customPageMeta)
							? string.Empty
							: "The custom page meta was empty. If this was not expected, please try again or contact support."
					};
				}

				case SetCustomPageMeta:
				{
					var pageId = ActionParameters.GetInt("pageId");
					var meta = ActionParameters.GetString("meta");
					var response = await BrokerWebsiteNavigationBL.SetCustomPageMetaAsync(pageId, meta);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Custom Page Meta saving was unsuccessful! Please try again or contact support."
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
        }
    }
}