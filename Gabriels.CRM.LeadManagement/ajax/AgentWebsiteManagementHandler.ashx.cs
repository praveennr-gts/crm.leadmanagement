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
		private const string PaymentSuccessful = "paymentSuccessful";
		private const string PaymentFailed = "paymentFailed";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IAgentWebsiteManagementBL AgentWebsiteManagementBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/*
				 * check if the website was changed since the last publish
				 * - if true, enable button;
				 * - if false, disable button.
				 */
				case IsPublishButtonEnabled:
				{
					var response = await AgentWebsiteManagementBL.HasWebsiteChangedSincePublish(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				/*
				 * check if payment was already completed:
				 * - if true, show Publish button;
				 * - if false, show Purchase button.
				 */
				case IsPurchaseButtonEnabled:
				{
					var response = await AgentWebsiteManagementBL.IsPaymentCompleted(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = string.Empty
					};
				}

				/*
				 * if payment is completed with success:
				 * - redirect back to Design Studio (url for the callback in the initial Stripe call);
				 * - show a success modal to inform the agent the website is ready (url with success parameter for the callback in the initial Stripe call);
				 * - mark website (the Active Media slides?!) to be send to Affinity (send mark request to the DB);
				 * - send the user the welcome email (send notification from BE? mark notification as Welcome email).
				 */
				case PaymentSuccessful:
				{
					var response = await AgentWebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The website couldn't be marked for synchronization in Affinity. Please try again or contact the support team."
					};
				}

				/*
				 * if payment fails:
				 * - redirect to Design Studio (url for the callback in the initial Stripe call);
				 * - show an error modal (url with error parameter for the callback in the initial Stripe call);
				 * - at the scheduled time, if the agent did not retry, we send the user the email to ask if he wants to retry the payment - CLM-15685
				 * (send notification from BE? mark notification as Retry payment).
				 */
				case PaymentFailed:
				{
					break;
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			return null;
		}
	}
}