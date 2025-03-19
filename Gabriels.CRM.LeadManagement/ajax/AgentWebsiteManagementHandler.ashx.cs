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

		public IWebsiteManagementBL WebsiteManagementBL { get; set; }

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
					return new ProcessActionResult
					{
						Status = true,
						Data = await WebsiteManagementBL.HasWebsiteChangedSincePublish(),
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
					return new ProcessActionResult
					{
						Status = true,
						Data = !await WebsiteManagementBL.IsPaymentCompleted(),
						Message = string.Empty
					};
				}

				case PublishButtonWasPushed:
				{
					//TODO: move currentUser inside the NavigationManagementBL class logic and remove it from here
					await NavigationManagementBL.TryGetAndSaveNavigationAsync(LeadManagementHelper.AdminAPIUrl, 
						currentUser);

					var response = await WebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity();

					if (response.IdStatus)
					{
						return new ProcessActionResult()
						{
							Status = response.IdStatus,
							Data = new
							{
								websiteUrl = response.Details
							},
							Message = string.Empty
						};
					}

					return new ProcessActionResult
					{
						Status = response.IdStatus,
						Data = new
						{
							supportEmail = response.Details,
							errorNo = response.ErrorNo,
							idTicket = response.IdTicket
						},
						Message = string.Empty
					};
				}

				case GetLastPublishDate:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							LastPublishDate = await WebsiteManagementBL.GetLastPublishDate()
						},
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
