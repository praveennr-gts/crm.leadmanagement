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
		private const string GetWidgetsStatsConfiguration = "GetWidgetsStatsConfiguration";
		private const string GetDashboardWidgetsConfiguration = "GetDashboardWidgetsConfiguration";
		private const string GetLeadSummaryConfiguration = "GetLeadSummaryConfiguration";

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
															: await ConfigurationBL.GetLeadStatusesAsync(user.IdAccountGroup, user.IdAccount);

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
				case GetWidgetsStatsConfiguration:
					{
						var result = ShouldMockData ? Builder<WidgetsStatsConfiguration>.CreateNew().Build()
													: await ConfigurationBL.GetWidgetsStatsConfigurationAsync();
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								widgetsStatsConfiguration = result
							}
						};
					}
				case GetDashboardWidgetsConfiguration:
					{
						var result = ShouldMockData ? Builder<DashboardWidgetsConfiguration>.CreateNew().Build()
															: await ConfigurationBL.GetDashboardWidgetsConfigurationAsync();
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								dashboardWidgetsConfiguration = result
							}
						};
					}
				case GetLeadSummaryConfiguration:
					{
						var result = ShouldMockData ? Builder<LeadSummaryWidgetConfiguration>.CreateNew().Build()
															: await ConfigurationBL.GetLeadSummaryWidgetConfigurationAsync();
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								leadSummaryWidgetConfiguration = result
							}
						};
					}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}