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
		private const string SetMLSActiveStatus = "SetMLSActiveStatus";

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
					var isNewMls = ActionParameters.GetBoolOrNull("isNewMLS") ?? false;

					return new ProcessActionResult
					{
						//TODO: change status to true and use in FE the Data instead of Status
						//by convention, the status represents the ajax call's status, the data represents the ajax's call result/response.
						Status = await BrokerBL.MlsApprovalNotificationAsync(mlsName, isNewMls),
						Data = null,
						// TODO: add custom message here, if Status = false
						//Message = response
						//	? string.Empty
						//	: "Custom error message."
					};
				}

				case ApproveMLSForWebsite:
				{
					var idWebsite = ActionParameters.GetInt("IdWebsite");
					var idMls = ActionParameters.GetInt("IdMLS");

					var response = await BrokerBL.AddMlsToWebsiteAsync(LeadManagementHelper.AdminAPIUrl, idWebsite, idMls);

					return new ProcessActionResult
					{
						Status = true,
						Data = response
					};
				}

				case SetMLSActiveStatus:
				{
					var idMLS = ActionParameters.GetInt("IdMLS");
					var isActive = ActionParameters.GetBoolOrNull("IsActive") ?? false;

					var response = await BrokerBL.SetMlsActiveStatusAsync(LeadManagementHelper.AdminAPIUrl, idMLS, isActive);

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
