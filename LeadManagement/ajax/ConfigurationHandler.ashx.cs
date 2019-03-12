using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using FizzWare.NBuilder;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace LeadManagement.ajax
{
	public class ConfigurationHandler : AjaxHandler
	{
		private const string GetPropertyTypesAction = "GetPropertyTypes";
		private const string GetLifeStylesAction = "GetLifeStyles";
		private const string GetChannelsAction = "GetChannels";
		private const string GetClientCustomerTypesAction = "GetClientCustomerTypes";
		private const string GetPropertyDescriptionTypesAction ="GetPropertyDescriptionTypes";
		private const string GeLeadStatusesAction ="GetLeadStatuses";
		private const string GetContactSecondaryOwnerConfigurationAction = "GetContactSecondaryOwnerConfiguration";
		private const string GetFollowUpLeadConfigurationAction = "GetFollowUpLeadConfiguration";
		private const string GetLeadStatusesAction = "GetLeadStatuses";
		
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
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							leadStatuses = UserController.GetLeadStatus().Select(kvp => new {IdLeadStatus = kvp.Value, Name = kvp.Key})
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
						var result = ShouldMockData ? Builder<FollowUpLeadConfiguration>.CreateListOfSize(2).Build()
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
				case GetLeadStatusesAction:
					{
						var result = ShouldMockData ? Builder<LeadStatus>.CreateListOfSize(2).Build()
													: await ConfigurationBL.GetLeadStatusesAsync();
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								leadStatuses = result
							}
						};
					}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}