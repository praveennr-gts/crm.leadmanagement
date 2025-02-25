using Gabriels.CRM.BusinessLayer.Account;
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
        public IAccountBL AccountBL { get; set; }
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
					var email = ActionParameters.GetString("Email");
					if(await AccountBL.CheckIfUserEmailIsAvailableAsync(
                            email?.ToLower().Trim()))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Email already exist.",
							Data = null
						};
					}

					var status = await BrokerBL.AddAdminUserAsync(
							ActionParameters.GetString("Name"),
							email,
							ActionParameters.GetString("ProfileImageURL"),
							ActionParameters.GetBoolOrNull("Active") ?? false);

					return new ProcessActionResult
					{						
						Status = status,
                        Message = status ? "Admin user added successfully." : "Failed to add admin user.",
                        Data = null
					};
				}
				case UpdateAdminUser:
				{
					var email = ActionParameters.GetStringOrNull("Email");
                    if (!string.IsNullOrEmpty(email) && await AccountBL.CheckIfUserEmailIsAvailableAsync(
                            email?.ToLower().Trim()))
					{
						return new ProcessActionResult
						{						
							Status = false,
							Message = "Email already exist.",
							Data = null
						};
					}

					var status = await BrokerBL.UpdateAdminUserAsync(
                            ActionParameters.GetInt("IdAppUser"),
                            ActionParameters.GetString("Name"),
                            email,
                            ActionParameters.GetString("ProfileImageURL"),
                            ActionParameters.GetBoolOrNull("Active") ?? false);

					if (status && AuthenticationManager.CurrentUser.IdAppUser == ActionParameters.GetInt("IdAppUser"))
					{						
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
					}

					return new ProcessActionResult
					{						
						Status = status,
                        Message = status ? "Admin user updated successfully." : "Failed to update admin user.",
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
