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

		public IBrokerBL BrokerBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetBrokerWebsites:
				{
					var searchTerm = ActionParameters.GetString("keyword");

					var result = await BrokerBL.GetActiveBrokerWebsitesAsync(searchTerm);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							Websites = result
						}
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
