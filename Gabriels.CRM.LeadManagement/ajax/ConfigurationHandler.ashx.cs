using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LeadManagement.ajax
{
	public class ConfigurationHandler : AjaxHandler
	{
		private const string GetPropertyTypesAction = "GetPropertyTypes";
		private const string GetLifeStylesAction = "GetLifeStyles";
		private const string GetChannelsAction = "GetChannels";
		private const string GetClientCustomerTypesAction = "GetClientCustomerTypes";
		private const string GetPropertyDescriptionTypesAction = "GetPropertyDescriptionTypes";
		private const string GetContactSecondaryOwnerConfigurationAction = "GetContactSecondaryOwnerConfiguration";
		private const string GetFollowUpLeadConfigurationAction = "GetFollowUpLeadConfiguration";
		private const string GetContactStatusesAction = "GetContactStatuses";
		private const string GetPropertyPurposes = "GetPropertyPurposes";
		private const string GetDashboardWidgetsConfiguration = "GetDashboardWidgetsConfiguration";
		private const string GetLeadSummaryConfiguration = "GetLeadSummaryConfiguration";
		private const string GetWidgetsStatsConfiguration = "GetWidgetsStatsConfiguration";
		private const string GetDuplicatedContactsWidgetConfiguration = "GetDuplicatedContactsWidgetConfiguration";

		private const string GetDuplicatedContactsNotificationWidgetConfiguration =
			"GetDuplicatedContactsNotificationWidgetConfiguration";

		private const string GetRecentInquiriesWidgetConfiguration = "GetRecentInquiriesWidgetConfiguration";
		private const string GetSalesPipelineWidgetConfiguration = "GetSalesPipelineWidgetConfiguration";
		private const string GetCalendarEventsWidgetConfiguration = "GetCalendarEventsWidgetConfiguration";
		private const string GetNewListingsWidgetConfiguration = "GetNewListingsWidgetConfiguration";
		private const string GetMarketPulseWidgetConfiguration = "GetMarketPulseWidgetConfiguration";
		private const string GetNewsWidgetConfiguration = "GetNewsWidgetConfiguration";
		private const string GetValidatorConfiguration = "GetValidatorConfiguration";
		private const string GetDocumentsSignConfiguration = "GetDocuSignConfiguration";
		private const string GetContactTitles = "GetContactTitles";
		private const string GetUserStatusesAction = "GetUserStatuses";
		private const string GetBuyerTypes = "GetBuyerTypes";
		private const string GetContactManagerColumnsConfiguration = "GetContactManagerColumnsConfiguration";
		private const string GetListingEntryTypes = "GetListingEntryTypes";
		private const string GetAlertTypes = "GetAlertTypes";
		private const string GetLevelOfInterest = "GetLevelOfInterest";
		private const string GetLeadTypeByContext = "GetLeadTypeByContext";
		private const string GetMenuLinks = "GetMenuLinks";
		private const string GetCampaignEmailLimits = "GetCampaignEmailLimits";
		private const string GetRegisterUserCities = "GetRegisterUserCities";
		private const string GetPaymentTypes = "GetPaymentTypes";
		private const string GetListingEnhancementConfiguration = "GetListingEnhancementConfiguration";
		private const string GetPhoneTypes = "GetPhoneTypes";
		private const string GetSSLTicketStatusTypes = "GetSSLTicketStatusTypes";
		private const string GetHomePageTemplateCategories = "GetHomePageTemplateCategories";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				case GetPropertyTypesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							propertyTypes = await ConfigurationBL.GetPropertyTypesAsync()
						}
					};
				}

				case GetLifeStylesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							lifeStyles = await ConfigurationBL.GetLifeStylesAsync()
						}
					};
				}

				case GetChannelsAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							channels = await ConfigurationBL.GetChannelsAsync()
						}
					};
				}

				case GetClientCustomerTypesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							clientCustomerTypes =
								await ConfigurationBL.GetClientCustomerTypesAsync(user.Website.IdWebsite)
						}
					};
				}

				case GetPropertyDescriptionTypesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							propertyDescriptionTypes = await ConfigurationBL.GetPropertyDescriptionTypesAsync()
						}
					};
				}

				case GetContactStatusesAction:
				{
					var result = ShouldMockData
						? Builder<ContactStatus>.CreateListOfSize(2).Build()
						: await ConfigurationBL.GetContactStatusesAsync(user.CurrentContext.IdAppUserContext);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							contactStatuses = result
						}
					};
				}

				case GetContactSecondaryOwnerConfigurationAction:
				{
					var result = ShouldMockData
						? Builder<ContactSecondaryOwnerConfiguration>.CreateListOfSize(2).Build()
						: await ConfigurationBL.GetContactSecondaryOwnerConfigurationInfoAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							contactSecondaryOwnerConfiguration = result
						}
					};
				}

				case GetFollowUpLeadConfigurationAction:
				{
					var result = ShouldMockData
						? Builder<FollowUpLeadConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetFollowUpLeadConfigurationInfoAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							followUpLeadConfiguration = result
						}
					};
				}

				case GetPropertyPurposes:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							propertyPurposes = await ConfigurationBL.GetPropertyPurposesAsync()
						}
					};
				}

				case GetDashboardWidgetsConfiguration:
				{
					var result = ShouldMockData
						? Builder<DashboardWidgetsConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetDashboardWidgetsConfigurationAsync(user.CurrentContext
							.IdAppUserContext);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetLeadSummaryConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetLeadSummaryWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetWidgetsStatsConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetWidgetsStatsConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetDuplicatedContactsWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetDuplicatedContactsWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetDuplicatedContactsNotificationWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetDuplicatedContactsNotificationWidgetConfigurationAsync(user.Website
							.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetRecentInquiriesWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetRecentInquiriesWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetSalesPipelineWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetSalesPipelineWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetCalendarEventsWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetCalendarEventsWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetNewListingsWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetNewListingsWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetMarketPulseWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetMarketPulseWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetNewsWidgetConfiguration:
				{
					var result = ShouldMockData
						? Builder<WidgetConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetNewsWidgetConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetValidatorConfiguration:
				{
					var result = await ConfigurationBL.GetValidatorConfigurationAsync(user.Website.ClientIdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetDocumentsSignConfiguration:
				{
					var result = ShouldMockData
						? Builder<DocuSignConfiguration>.CreateNew().Build()
						: await ConfigurationBL.GetDocuSignConfigurationAsync(user.Website.IdWebsite);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = result
						}
					};
				}

				case GetContactTitles:
				{
					var results = await ConfigurationBL.GetContactTitlesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {titles = results}
					};
				}

				case GetUserStatusesAction:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							lifeStyles = await ConfigurationBL.GetUserStatusesAsync()
						}
					};
				}

				case GetBuyerTypes:
				{
					var results = await ConfigurationBL.GetBuyerTypesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {buyers = results}
					};
				}

				case GetContactManagerColumnsConfiguration:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = await ConfigurationBL.GetContactManagerColumnsConfigurationAsync()
						}
					};
				}

				case GetListingEntryTypes:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							entryTypes = await ConfigurationBL.GetListingEntryTypesAsync()
						}
					};
				}

				case GetAlertTypes:
				{
					var results = await ConfigurationBL.GetAlertTypesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {alertTypes = results}
					};
				}

				case GetLevelOfInterest:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							levelOfInterest = await ConfigurationBL.GetLevelOfInterestAsync()
						}
					};
				}

				case GetLeadTypeByContext:
				{
					var leadTypes = await ConfigurationBL.GetLeadTypeByContextAsync(user);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							leadType = leadTypes.Select(lt => new KeyValuePair<string, int>(lt.Name, lt.IdLeadType))
						}
					};
				}

				case GetMenuLinks:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							links = await ConfigurationBL.GetMenuLinksAsync()
						}
					};
				}

				case GetCampaignEmailLimits:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							configuration = await ConfigurationBL.GetCampaignEmailLimitsAsync()
						}
					};
				}

				case GetRegisterUserCities:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							cities = await ConfigurationBL.GetRegisterUserCitiesAsync()
						}
					};
				}

				case GetPaymentTypes:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							paymentTypes = await ConfigurationBL.GetPaymentTypesAsync()
						}
					};
				}

				case GetListingEnhancementConfiguration:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await ConfigurationBL.GetListingEnhancementConfigurationAsync()
					};
				}

				case GetPhoneTypes:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							phoneTypes = await ConfigurationBL.GetPhoneTypesAsync()
						}
					};
				}

				case GetSSLTicketStatusTypes:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							sslTicketStatusTypes = await ConfigurationBL.GetSSLTicketStatusTypesAsync()
						}
					};
				}
				
				case GetHomePageTemplateCategories:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							templateCategories = await ConfigurationBL.GetHomePageTemplateCategoriesAsync()
						}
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
