using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for AgentWebsiteManagementHandler
	/// </summary>
	public class AgentWebsiteManagementHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string IsPublishButtonEnabled = "isPublishButtonEnabled";
		private const string IsPurchaseButtonEnabled = "isPurchaseButtonEnabled";
		private const string PublishButtonWasPushed = "publishButtonWasPushed";
		private const string GetLastPublishDate = "getLastPublishDate";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IAgentWebsiteManagementBL AgentWebsiteManagementBL { get; set; }

		public INavigationManagementBL NavigationManagementBL { get; set; }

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
					var response = await AgentWebsiteManagementBL.HasWebsiteChangedSincePublish(currentUser.IdAppUser,
						!currentUser.IsBroker);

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
					var response = await AgentWebsiteManagementBL.IsPaymentCompleted(currentUser.IdAppUser,
						!currentUser.IsBroker);

					return new ProcessActionResult
					{
						Status = true,
						Data = !response,
						Message = string.Empty
					};
				}

				case PublishButtonWasPushed:
				{
					await NavigationManagementBL.TryGetAndSaveNavigationAsync(LeadManagementHelper.AdminAPIUrl, currentUser);
					var response = await AgentWebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(currentUser.IdAppUser,
						!currentUser.IsBroker);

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
					var response = await AgentWebsiteManagementBL.GetLastPublishDate(currentUser.IdAppUser,
						!currentUser.IsBroker);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { LastPublishDate = response },
						Message = string.Empty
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
