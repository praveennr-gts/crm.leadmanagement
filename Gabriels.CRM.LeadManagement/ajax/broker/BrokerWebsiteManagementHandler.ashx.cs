using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using LeadManagement.ajax;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;
using HomePageStyleGuide = Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage.StyleGuide;
using HomePageTemplate = Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage.Template;
using IStyleManagementBL = Gabriels.CRM.BusinessLayer.BrokerWebsite.IStyleManagementBL;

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

		private const string GetStyleSection = "GetStyleSection";
		private const string SetStyleSection = "SetStyleSection";

		private const string RemoveHomePageTemplate = "removeHomePageTemplate";
		private const string SaveHomePageTemplate = "saveHomePageTemplate";
		private const string SetActiveHomePageTemplate = "setActiveHomePageTemplate";

		private const string MarkSetupCompleted = "markSetupCompleted";
		private const string IsSetupCompleted = "isSetupCompleted";
		private const string SaveAddress = "saveAddress";

		public IWebsiteManagementBL WebsiteManagementBL { get; set; }

		public IBrokerBL BrokerBL { get; set; }

		public IStyleManagementBL StyleManagementBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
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
					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.HasWebsiteChangedSincePublish(false)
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
					return new ProcessActionResult
					{
						Status = true,
						Data = !await WebsiteManagementBL.IsPaymentCompleted(false)
					};
				}

				/*
				 * represents if the broker has start the sync to the custom domain as well or not
				 * (are we in the paid phase or just in the staging one);
				 * return true/false
				 */
				case IsLaunchButtonEnabled:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = !await BrokerBL.IsWebsiteLaunchedAsync()
					};
				}

				/*
				 * the action of syncing to Admin API was triggered;
				 * (the Publish button is disabled until new modifications)
				 */
				case PublishButtonWasPushed:
				{
					var response = await WebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(false);

					if (response.IdStatus)
					{
						return new ProcessActionResult()
						{
							Status = response.IdStatus,
							Data = new
							{
								websiteUrl = response.Details
							},
							// TODO: add custom message here, if Status = false
							//Message = response
							//	? string.Empty
							//	: "Custom error message."
						};
					}

					return new ProcessActionResult
					{
						Status = response.IdStatus,
						Data = new
						{
							supportEmail = response.Details,
							errorNo = response.ErrorNo,
							idTicket = response.IdTicket
						},
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				/*
				 * the action of activating the syncing to the custom domain was triggered;
				 * the Launch button should be permanently deactivated and the payment phase
				 * should start for the broker website plan, the # of agents and for the # of MLSs.
				 */
				case LaunchButtonWasPushed:
				{
					var response = await WebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(false);

					if (!response.IdStatus)
					{
						return new ProcessActionResult
						{
							Status = response.IdStatus,
							Data = new
							{
								supportEmail = response.Details,
								errorNo = response.ErrorNo,
								idTicket = response.IdTicket
							},
							// TODO: add custom message here, if Status = false
							//Message = response
							//	? string.Empty
							//	: "Custom error message."
						};
					}

					var wasLaunched = await BrokerBL.MarkWebsiteLaunchedAsync();

					if (!wasLaunched.IdStatus)
					{
						return new ProcessActionResult
						{
							Status = wasLaunched.IdStatus,
							Data = new
							{
								supportEmail = wasLaunched.Details,
								errorNo = wasLaunched.ErrorNo,
								idTicket = wasLaunched.IdTicket
							},
							// TODO: add custom message here, if Status = false
							//Message = response
							//	? string.Empty
							//	: "Custom error message."
						};
					}

					return new ProcessActionResult()
					{
						Status = wasLaunched.IdStatus,
						Data = new
						{
							websiteUrl = wasLaunched.Details
						},
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				/*
				 * get the last synchronization date with Affinity;
				 * (no mater if it was just on the sub-domain or on the custom domain as well)
				 */
				case GetLastPublishDate:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							LastPublishDate = await WebsiteManagementBL.GetLastPublishDate(false)
						},
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				/*
				 * this action will get from Admin API the information needed for the Launch modal,
				 * regarding the # of agents/MLSs available to the current broker,
				 * before they start the payment phase.
				 */
				case GetLaunchInfo:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							// TODO: this will be mocked-up and added at a later stage, when Admin API will be ready and available.
							LaunchInfo = await BrokerBL.GetLaunchInfoAsync()
						},
					};
				}

				/*
				 * this action would save the start of the broker website trial period.
				 */
				case SaveBrokerWebsiteTrialPeriod:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await BrokerBL.SaveBrokerWebsiteTrialPeriod(),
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
					var footerText = ActionParameters.GetString("footerText");

					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.SaveFooterTextAsync(footerText),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case GetFooterText:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							FooterText = await WebsiteManagementBL.GetFooterTextAsync()
						},
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case GetHomePageTemplates:
				{
					var idCategory = ActionParameters.GetIntOrNull("idCategory");

					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.GetHomePageTemplatesAsync(idCategory),
					};
				}

				case GetHomePageTemplateById:
				{
					var idTemplate = ActionParameters.GetInt("idTemplate");

					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.GetHomePageTemplateByIdAsync(idTemplate),
					};
				}

				case SaveHomePageTemplate:
				{
					var homePageTemplate = JsonConvert.DeserializeObject<HomePageTemplate>(
						ActionParameters.GetString("data"));

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							TemplateId = await WebsiteManagementBL.SaveHomePageTemplateAsync(homePageTemplate)
						},
					};
				}

				case SetActiveHomePageTemplate:
				{
					var idTemplate = ActionParameters.GetString("idTemplate");

					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.SetActiveHomePageTemplateAsync(idTemplate),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case RemoveHomePageTemplate:
				{
					var idTemplate = ActionParameters.GetString("idTemplate");

					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.RemoveHomePageTemplateAsync(idTemplate),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case GetStyleGuide:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.GetStyleGuideAsync(),
					};
				}

				case SetStyleGuide:
				{
					var homePageStyleGuide = JsonConvert.DeserializeObject<HomePageStyleGuide>(
						ActionParameters.GetString("data"));

					return new ProcessActionResult
					{
						Status = await WebsiteManagementBL.SetStyleGuideAsync(homePageStyleGuide),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case GetStyleSection:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new { StyleSection = await StyleManagementBL.GetStyleSectionAsync() }
					};
				}

				case SetStyleSection:
				{
					var styleSection = ActionParameters.GetString("StyleSection");
					var response = await StyleManagementBL.SetStyleSectionAsync(styleSection);

					return new ProcessActionResult
					{
						Status = true,
						Message = response
							? string.Empty
							: "The Style Sections was not saved correctly. Please try again or contact support."
					};
				}

				case MarkSetupCompleted:
				{
					return new ProcessActionResult
					{
						Status = await BrokerBL.MarkBrokerageSettingsCompletedAsync(true),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case IsSetupCompleted:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await BrokerBL.GetBrokerageSettingsPageStatusAsync(),
					};
				}

				case SaveAddress:
				{
					var address = ActionParameters.GetString("address");
					var city = ActionParameters.GetString("city");
					var state = ActionParameters.GetString("state");
					var zipcode = ActionParameters.GetString("zipcode");
					var brandingLogo = ActionParameters.GetString("brandingLogo");

					var status = await BrokerBL.SaveAddressAsync(address, city, state, zipcode, brandingLogo);

					if (status)
					{
						await WebsiteSettingsBL.GetWebsiteSettingsAsync(clearCache: true);
					}

					return new ProcessActionResult
					{
						Status = status,
                        Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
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
