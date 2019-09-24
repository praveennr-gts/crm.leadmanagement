using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace LeadManagement.ajax
{
	public class ConfigurationHandler : AjaxHandler
	{
		private const string GetPropertyTypesAction = "GetPropertyTypes";
		private const string GetLifeStylesAction = "GetLifeStyles";
		private const string GetChannelsAction = "GetChannels";
		private const string GetClientCustomerTypesAction = "GetClientCustomerTypes";
		private const string GetPropertyDescriptionTypesAction = "GetPropertyDescriptionTypes";
		private const string GeLeadStatusesAction = "GetLeadStatuses";
		private const string GetContactSecondaryOwnerConfigurationAction = "GetContactSecondaryOwnerConfiguration";
		private const string GetFollowUpLeadConfigurationAction = "GetFollowUpLeadConfiguration";
		private const string GetLeadStatusesAction = "GetLeadStatuses";
		private const string GetPropertyPurposes = "GetPropertyPurposes";
		private const string GetDashboardWidgetsConfiguration = "GetDashboardWidgetsConfiguration";
		private const string GetLeadSummaryConfiguration = "GetLeadSummaryConfiguration";
		private const string GetWidgetsStatsConfiguration = "GetWidgetsStatsConfiguration";
		private const string GetDuplicatedContactsWidgetConfiguration = "GetDuplicatedContactsWidgetConfiguration";
		private const string GetDuplicatedContactsNotificationWidgetConfiguration = "GetDuplicatedContactsNotificationWidgetConfiguration";
		private const string GetRecentInquiriesWidgetConfiguration = "GetRecentInquiriesWidgetConfiguration";
		private const string GetSalesPipelineWidgetConfiguration = "GetSalesPipelineWidgetConfiguration";
		private const string GetCalendarEventsWidgetConfiguration = "GetCalendarEventsWidgetConfiguration";
		private const string GetNewListingsWidgetConfiguration = "GetNewListingsWidgetConfiguration";
		private const string GetMarketPulseWidgetConfiguration = "GetMarketPulseWidgetConfiguration";
		private const string GetNewsWidgetConfiguration = "GetNewsWidgetConfiguration";
		private const string GetValidatorConfiguration = "GetValidatorConfiguration";
		private const string GetDocusignConfiguration = "GetDocusignConfiguration";

		public IConfigurationBL ConfigurationBL { get; set; }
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
								clientCustomerTypes = await ConfigurationBL.GetClientCustomerTypesAsync(user.Website.IdWebsite)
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
				case GeLeadStatusesAction:
					{
						var result = ShouldMockData ? Builder<LeadStatus>.CreateListOfSize(2).Build()
															: await ConfigurationBL.GetLeadStatusesAsync(user.IdAppUser);

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								leadStatuses = result
							}
						};
					}
				case GetContactSecondaryOwnerConfigurationAction:
					{
						var result = ShouldMockData ? Builder<ContactSecondaryOwnerConfiguration>.CreateListOfSize(2).Build()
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
						var result = ShouldMockData ? Builder<FollowUpLeadConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<DashboardWidgetsConfiguration>.CreateNew().Build()
															: await ConfigurationBL.GetDashboardWidgetsConfigurationAsync(user.CurrentContext.IdAppUserContext);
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
															: await ConfigurationBL.GetDuplicatedContactsNotificationWidgetConfigurationAsync(user.Website.IdWebsite);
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = ShouldMockData ? Builder<WidgetConfiguration>.CreateNew().Build()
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
						var result = await ConfigurationBL.GetValidatorConfigurationAsync(user.Website.IdWebsite);
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								configuration = result
							}
						};
					}
				case GetDocusignConfiguration:
					{
						var result = ShouldMockData ? Builder<DocusignConfiguration>.CreateNew().Build()
															: await ConfigurationBL.GetDocusignConfigurationAsync(user.Website.IdWebsite);
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								configuration = result
							}
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}