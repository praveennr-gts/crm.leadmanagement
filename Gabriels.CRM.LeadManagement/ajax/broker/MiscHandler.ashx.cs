using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax.broker
{
	public class MiscHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string NotifyMlsApproval = "NotifyMlsApproval";
		private const string GetBrokerWebsites = "GetBrokerWebsites";

		public IBrokerBL BrokerBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case NotifyMlsApproval:
				{
					return new ProcessActionResult
					{
						Status = await BrokerBL.MlsApprovalNotificationAsync(ActionParameters.GetString("MlsName"), ActionParameters.GetBoolOrNull("isNewMLs") ?? false),
						Data = null
					};
				}
				case GetBrokerWebsites:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							Websites = await BrokerBL.GetActiveBrokerWebsitesAsync(ActionParameters.GetString("keyword"))
						}
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
