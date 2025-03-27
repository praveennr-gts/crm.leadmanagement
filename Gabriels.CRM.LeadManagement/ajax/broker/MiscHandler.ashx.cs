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

		private const string ApproveMLSForWebsite = "ApproveMLSForWebsite";
		private const string ActivateMLS = "ActivateMLS";
		private const string DeactivateMLS = "DeactivateMLS ";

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

				case NotifyMlsApproval:
				{
					var mlsName = ActionParameters.GetString("MlsName");

					var response = await BrokerBL.MlsApprovalNotificationAsync(mlsName);

					return new ProcessActionResult
					{
						//TODO: change status to true and use in FE the Data instead of Status
						//by convention, the status represents the ajax call's status, the data represents the ajax's call result/response.
						Status = response,
						Data = response
					};
				}

				case ApproveMLSForWebsite:
				{
					var idWebsite = ActionParameters.GetInt("IdWebsite");
					var idMls = ActionParameters.GetInt("IdMLS");

					var response = await BrokerBL.AddMlsToWebsiteAsync(idWebsite, idMls);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case ActivateMLS:
				{
					var idMLS = ActionParameters.GetString("IdMLS");
					
					var response = await BrokerBL.UpdateMlsStatusAsync(idMLS);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case DeactivateMLS:
				{
					var idMLS = ActionParameters.GetString("IdMLS");

					var response = await BrokerBL.UpdateMlsStatusAsync(idMLS, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}
	}
}
