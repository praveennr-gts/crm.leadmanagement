using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax.broker
{
	public class UserHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetAdminUsers = "GetAdminUsers";
		private const string AddAdminUser = "AddAdminUser";
		private const string UpdateAdminUser = "UpdateAdminUser";
		private const string DeleteAdminUser = "DeleteAdminUser";
		private const string UpdateProfile = "UpdateProfile";

		public IBrokerBL BrokerBL { get; set; }
        public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetAdminUsers:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							users = await BrokerBL.GetAdminUsersAsync()
						}
					};
				}
				case AddAdminUser:
				{
					return new ProcessActionResult
					{
						Status = await BrokerBL.AddAdminUserAsync(
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Email"),
							ActionParameters.GetString("ProfileImageURL"),
							ActionParameters.GetBoolOrNull("Active") ?? false
						),
						Data = null
					};
				}
				case UpdateAdminUser:
				{
					var status = await BrokerBL.UpdateAdminUserAsync(
                            ActionParameters.GetInt("IdAppUser"),
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetString("Email"),
                            ActionParameters.GetString("ProfileImageURL"),
                            ActionParameters.GetBoolOrNull("Active") ?? false
							);

					if (status && AuthenticationManager.CurrentUser.IdAppUser == ActionParameters.GetInt("IdAppUser"))
					{						
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
					}

					return new ProcessActionResult
					{
						Status = status,
						Data = null
					};
				}
				case DeleteAdminUser:
				{
					return new ProcessActionResult
					{
						Status = await BrokerBL.DeleteAdminUserAsync(
							ActionParameters.GetInt("IdAppUser")
						),
						Data = null
					};
				}
				case UpdateProfile:
				{
					var status = await BrokerBL.UpdateProfileAsync(
                            ActionParameters.GetString("Name"),
                            ActionParameters.GetString("Email"),
                            ActionParameters.GetString("Password"),
                            ActionParameters.GetString("ProfileRoundelImageUrl")
							);

					if (status)
					{						
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
					}

                    return new ProcessActionResult
					{
						Status = status,
						Data = null
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
