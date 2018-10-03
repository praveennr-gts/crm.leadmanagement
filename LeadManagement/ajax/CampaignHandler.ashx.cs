using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Campaign;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
	public class CampaignHandler : AjaxHandler
	{
		private const string UpdateCampaignScheduledDateTime = "UpdateCampaignScheduledDateTime";

		public ICampaignBL CampaignBL { get; set; }
		public IAuthorizationManager AuthorizationManager{ get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case UpdateCampaignScheduledDateTime:
				{
					var status = false;

					if(AuthorizationManager.IsUserAuthorized(PermissionKey.UpdateCampaignScheduledDateTime))
					{
						var scheduledDateTime = ActionParameters.GetDateTimeOrNull("scheduledDateTime");
						if (scheduledDateTime != null)
						{
							status = await CampaignBL.UpdateCampaignScheduledDateTimeAsync(ActionParameters.GetInt("idCampaign"), scheduledDateTime.Value);
						}
					}
					return new ProcessActionResult
					{
						Status = status
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}