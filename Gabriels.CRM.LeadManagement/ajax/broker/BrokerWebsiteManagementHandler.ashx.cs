using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.broker
{
	/// <summary>
	/// Summary description for AgentWebsiteManagementHandler
	/// </summary>
	public class BrokerWebsiteManagementHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string IsPublishButtonEnabled = "isPublishButtonEnabled";
		private const string IsPurchaseButtonEnabled = "isPurchaseButtonEnabled";
		private const string PublishButtonWasPushed = "publishButtonWasPushed";
		private const string GetLastPublishDate = "getLastPublishDate";

		private const string SaveBrokerWebsiteTrialPeriod = "saveBrokerWebsiteTrialPeriod";
		private const string GetBrokerWebsiteTrialPeriod = "getBrokerWebsiteTrialPeriod";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IAgentWebsiteManagementBL AgentWebsiteManagementBL { get; set; }

		public IBrokerBL BrokerBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/*
				 * check if the website was changed since the last publish
				 * - if true, enable button;
				 * - if false, disable button.
				 */
				case IsPublishButtonEnabled:
				{
					var response = await AgentWebsiteManagementBL.HasWebsiteChangedSincePublish(currentUser.IdAppUser, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				/*
				 * check if payment was already completed:
				 * - if true, show Purchase button;
				 * - if false, show Publish button.
				 */
				case IsPurchaseButtonEnabled:
				{
					var response = await AgentWebsiteManagementBL.IsPaymentCompleted(currentUser.IdAppUser, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = !response,
						Message = string.Empty
					};
				}

				case PublishButtonWasPushed:
				{
					var response = await AgentWebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(currentUser.IdAppUser, false);

					if (response.IdStatus)
					{
						return new ProcessActionResult()
						{
							Status = response.IdStatus,
							Data = new { websiteUrl = response.Details },
							Message = string.Empty
						};
					}

					return new ProcessActionResult
					{
						Status = response.IdStatus,
						Data = new { supportEmail = response.Details, errorNo = response.ErrorNo },
						Message = string.Empty
					};
				}

				case GetLastPublishDate:
				{
					var response = await AgentWebsiteManagementBL.GetLastPublishDate(currentUser.IdAppUser, false);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { LastPublishDate = response },
						Message = string.Empty
					};
				}

				case SaveBrokerWebsiteTrialPeriod:
				{
					var response = await BrokerBL.SaveBrokerWebsiteTrialPeriod();

					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				case GetBrokerWebsiteTrialPeriod:
				{
					var result = await BrokerBL.GetBrokerWebsiteTrialPeriod();

					return new ProcessActionResult
					{
						Status = result != null,
						Data = new
						{
							result?.IdAppUser,
							result?.TrialStartDate,
							result?.TrialEndDate,
							result?.IsClientInTrialPeriod,
							result?.IsPaymentCompleted
						},
						Message = result != null
							? string.Empty
							: "There's no data regarding this agent's trial period."
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
