using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
	/// <summary>
	/// Summary description for AgentWebsiteManagementHandler
	/// </summary>
	public class BrokerWebsiteManagementHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string IsPublishButtonEnabled = "isPublishButtonEnabled";
		private const string IsPurchaseButtonEnabled = "isPurchaseButtonEnabled";
		private const string IsLaunchButtonEnabled = "isLaunchButtonEnabled";

		private const string PublishButtonWasPushed = "publishButtonWasPushed";
		private const string LaunchButtonWasPushed = "launchButtonWasPushed";

		private const string GetLastPublishDate = "getLastPublishDate";
		private const string GetLaunchInfo = "getLaunchInfo";

		private const string SaveBrokerWebsiteTrialPeriod = "saveBrokerWebsiteTrialPeriod";
		private const string GetBrokerWebsiteTrialPeriod = "getBrokerWebsiteTrialPeriod";

		private const string SetFooterText = "setFooterText";
		private const string GetFooterText = "getFooterText";

		private const string GetHomePageTemplates = "getHomePageTemplates";
		private const string GetHomePageTemplateById = "getHomePageTemplateById";
		private const string GetStyleGuide = "getStyleGuide";
		private const string SetStyleGuide = "setStyleGuide";
		private const string RemoveHomePageTemplate = "removeHomePageTemplate";
		private const string SaveHomePageTemplate = "saveHomePageTemplate";
		private const string SetActiveHomePageTemplate = "setActiveHomePageTemplate";

        private const string MarkSetupCompleted = "markSetupCompleted";
        private const string IsSetupCompleted = "isSetupCompleted";

        public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IWebsiteManagementBL WebsiteManagementBL { get; set; }

		public IBrokerBL BrokerBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/*
				 * there are settings available/saved that were not synced to Admin API;
				 * check if the website was changed since the last publish
				 * - if true, enable button;
				 * - if false, disable button.
				 */
				case IsPublishButtonEnabled:
				{
					var response = await WebsiteManagementBL.HasWebsiteChangedSincePublish(currentUser.IdAppUser, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				/*
				 * the broker didn't pay anything yet (including the broker website plan);
				 * check if payment was already completed:
				 * - if true, show Purchase button;
				 * - if false, show Publish button.
				 */
				case IsPurchaseButtonEnabled:
				{
					var response = await WebsiteManagementBL.IsPaymentCompleted(currentUser.IdAppUser, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = !response,
						Message = string.Empty
					};
				}

				/*
				 * represents if the broker has start the sync to the custom domain as well or not
				 * (are we in the paid phase or just in the staging one);
				 * return true/false
				 */
				case IsLaunchButtonEnabled:
				{
					var response = await BrokerBL.IsWebsiteLaunchedAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = !response,
						Message = string.Empty
					};
				}

				/*
				 * the action of syncing to Admin API was triggered;
				 * (the Publish button is disabled until new modifications)
				 */
				case PublishButtonWasPushed:
				{
					var response = await WebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(currentUser.IdAppUser, false);

					if (response.IdStatus)
					{
						return new ProcessActionResult()
						{
							Status = response.IdStatus,
							Data = new { websiteUrl = response.Details },
							Message = string.Empty
						};
					}

					return new ProcessActionResult
					{
						Status = response.IdStatus,
						Data = new { supportEmail = response.Details, errorNo = response.ErrorNo, idTicket = response.IdTicket },
						Message = string.Empty
					};
				}

				/*
				 * the action of activating the syncing to the custom domain was triggered;
				 * the Launch button should be permanently deactivated and the payment phase
				 * should start for the broker website plan, the # of agents and for the # of MLSs.
				 */
				case LaunchButtonWasPushed:
				{
					var response = await WebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(currentUser.IdAppUser, false);

					if (!response.IdStatus)
					{
						return new ProcessActionResult
						{
							Status = response.IdStatus,
							Data = new { supportEmail = response.Details, errorNo = response.ErrorNo, idTicket = response.IdTicket },
							Message = string.Empty
						};
					}

					var wasLaunched = await BrokerBL.MarkWebsiteLaunchedAsync();

					return new ProcessActionResult()
					{
						Status = response.IdStatus && wasLaunched,
						Data = new { websiteUrl = response.Details },
						Message = string.Empty
					};
				}

				/*
				 * get the last synchronization date with Affinity;
				 * (no mater if it was just on the sub-domain or on the custom domain as well)
				 */
				case GetLastPublishDate:
				{
					var response = await WebsiteManagementBL.GetLastPublishDate(currentUser.IdAppUser, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { LastPublishDate = response },
						Message = string.Empty
					};
				}

				/*
				 * this action will get from Admin API the information needed for the Launch modal,
				 * regarding the # of agents/MLSs available to the current broker,
				 * before they start the payment phase.
				 */
				case GetLaunchInfo:
				{
					// TODO: this will be mocked-up and added at a later stage, when Admin API will be ready and available.
					var response = await BrokerBL.GetLaunchInfoAsync();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { LaunchInfo = response },
						Message = string.Empty
					};
				}

				/*
				 * this action would save the start of the broker website trial period.
				 */
				case SaveBrokerWebsiteTrialPeriod:
				{
					var response = await BrokerBL.SaveBrokerWebsiteTrialPeriod();

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				/*
				 * this action gets the info related to the broker website trial period.
				 */
				case GetBrokerWebsiteTrialPeriod:
				{
					var result = await BrokerBL.GetBrokerWebsiteTrialPeriod();

					return new ProcessActionResult
					{
						Status = result != null,
						Data = new
						{
							result?.IdAppUser,
							result?.TrialStartDate,
							result?.TrialEndDate,
							result?.IsClientInTrialPeriod,
							result?.IsPaymentCompleted
						},
						Message = result != null
							? string.Empty
							: "There's no data regarding this agent's trial period."
					};
				}

				case SetFooterText:
				{
					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.SaveFooterTextAsync(currentUser.IdAppUser, ActionParameters.GetString("footerText")),
						Data = null,
						Message = string.Empty
					};
				}

				case GetFooterText:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							FooterText = await WebsiteManagementBL.GetFooterTextAsync(currentUser.IdAppUser)
						},
						Message = string.Empty
					};
				}

				case GetHomePageTemplates:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.GetHomePageTemplatesAsync(currentUser.IdAppUser, ActionParameters.GetIntOrNull("idCategory")),
						Message = string.Empty
					};
				}

				case GetHomePageTemplateById:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.GetHomePageTemplateByIdAsync(ActionParameters.GetInt("idTemplate")),
						Message = string.Empty
					};
				}

				case SaveHomePageTemplate:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new {
							TemplateId = await WebsiteManagementBL.SaveHomePageTemplateAsync(currentUser.IdAppUser, JsonConvert.DeserializeObject<BusinessLayer.Entities.BrokerWebsite.HomePage.Template>(ActionParameters.GetString("data")))
						},
						Message = string.Empty
					};
				}

				case SetActiveHomePageTemplate:
				{
					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.SetActiveHomePageTemplateAsync(currentUser.IdAppUser, ActionParameters.GetString("idTemplate")),
						Data = null,
						Message = string.Empty
					};
				}

				case RemoveHomePageTemplate:
				{
					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.RemoveHomePageTemplateAsync(currentUser.IdAppUser, ActionParameters.GetString("idTemplate")),
						Data = null,
						Message = string.Empty
					};
				}

				case GetStyleGuide:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.GetStyleGuideAsync(currentUser.IdAppUser),
						Message = string.Empty
					};
				}

				case SetStyleGuide:
				{
					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.SetStyleGuideAsync(currentUser.IdAppUser, JsonConvert.DeserializeObject<BusinessLayer.Entities.BrokerWebsite.HomePage.StyleGuide>(ActionParameters.GetString("data"))),
						Data = null,
						Message = string.Empty
					};
				}

				case MarkSetupCompleted:
				{
					return new ProcessActionResult
					{
						Status = await BrokerBL.MarkBrokerageSettingsCompletedAsync(true),
						Data = null,
						Message = string.Empty
					};
				}

				case IsSetupCompleted:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await BrokerBL.GetBrokerageSettingsPageStatusAsync(),
						Message = string.Empty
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
