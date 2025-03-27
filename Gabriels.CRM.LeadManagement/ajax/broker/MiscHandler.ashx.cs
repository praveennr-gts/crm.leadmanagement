using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
	public class MiscHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetBrokerWebsites = "GetBrokerWebsites";
		private const string NotifyMlsApproval = "NotifyMlsApproval";

		public IBrokerBL BrokerBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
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
				case NotifyMlsApproval:
				{
					return new ProcessActionResult
					{
						Status = await BrokerBL.MlsApprovalNotificationAsync(ActionParameters.GetString("MlsName")),
						Data = null
					};
				}
				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
