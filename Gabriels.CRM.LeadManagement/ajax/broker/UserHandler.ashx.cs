using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.LeadManagement;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
	public class UserHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetAdminUsers = "GetAdminUsers";
		private const string AddAdminUser = "AddAdminUser";
		private const string UpdateAdminUser = "UpdateAdminUser";
		private const string DeleteAdminUser = "DeleteAdminUser";

		public IBrokerBL BrokerBL { get; set; }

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
					return new ProcessActionResult
					{
						Status = await BrokerBL.UpdateAdminUserAsync(
							ActionParameters.GetInt("IdAppUser"),
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Email"),
							ActionParameters.GetString("ProfileImageURL"),
							ActionParameters.GetBoolOrNull("Active") ?? false
						),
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
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}