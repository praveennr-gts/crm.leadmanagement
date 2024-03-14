using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using LeadManagement.ajax;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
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
		private const string CreateAgentWebsiteCheckoutSession = "CreateAgentWebsiteCheckoutSession";

		private const string PaymentSuccessful = "paymentSuccessful";
		private const string PaymentFailed = "paymentFailed";

		private const string CardPaymentMethodType = "card";
		private const string StripeSessionModeSubscription = "subscription";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IAgentWebsiteManagementBL AgentWebsiteManagementBL { get; set; }

		public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var settings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();
			StripeConfiguration.ApiKey = settings.StripeSecretApiKeyAgentWebsite;
			var stripePublishableApiKey = settings.StripePublishableApiKeyAgentWebsite;
			var sessionService = new SessionService();

			var currentUser = ApplicationUserProvider.GetApplicationUser();
			var hostUrl = string.IsNullOrWhiteSpace(HttpContext.Current.Request.Url.Host)
				? currentUser.Website.VelocityWebsiteUrl
				: HttpContext.Current.Request.Url.Host;

			switch (action)
			{
				/*
				 * check if the website was changed since the last publish
				 * - if true, enable button;
				 * - if false, disable button.
				 */
				case IsPublishButtonEnabled:
				{
					var response = await AgentWebsiteManagementBL.HasWebsiteChangedSincePublish(
						currentUser.IdAppUser);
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
					var response = await AgentWebsiteManagementBL.IsPaymentCompleted(currentUser.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = !response,
						Message = string.Empty
					};
				}

				case PublishButtonWasPushed:
				{
					var response = await AgentWebsiteManagementBL.MarkWebsiteToBeSyncedToAffinity(
                        currentUser.IdAppUser);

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
                            errorNo = response.ErrorNo
                        },
                        Message = string.Empty
					};
				}

				case GetLastPublishDate:
				{
					var response = await AgentWebsiteManagementBL.GetLastPublishDate(currentUser.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = new { LastPublishDate = response },
						Message = string.Empty
					};
				}

				// this action creates and retrieves to UI the Stripe object needed to make the payment request
				case CreateAgentWebsiteCheckoutSession:
				{

					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = new List<SessionLineItemOptions>
						{
							new SessionLineItemOptions
							{
								Price = settings.StripeSubscriptionAgentWebsitePriceId, Quantity = 1
							}
						},
						Mode = StripeSessionModeSubscription,
						SuccessUrl =
							$"https://{hostUrl}/AgentWebsitePage?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl =
							$"https://{hostUrl}/AgentWebsitePage?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.MonthlyAgentWebsite);
					var stripeSession = await sessionService.CreateAsync(options);
					await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
						null, stripeSession.Id);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							sessionId = stripeSession.Id,
							stripeKey = stripePublishableApiKey
						}
					};
				}

				/*
				 * if payment is completed with success:
				 * - redirect back to Design Studio (url for the callback in the initial Stripe call);
				 * - show a success modal to inform the agent the website is ready (url with success parameter for the callback in the initial Stripe call);
				 * - mark website (the Active Media slides?!) to be send to Affinity (send mark request to the DB);
				 * - send the user the welcome email (send notification from BE? mark notification as Welcome email).
				 * -----
				 * if payment fails:
				 * - redirect to Design Studio (url for the callback in the initial Stripe call);
				 * - show an error modal (url with error parameter for the callback in the initial Stripe call);
				 * - at the scheduled time, if the agent did not retry, we send the user the email to ask if he wants to retry the payment - CLM-15685
				 * (send notification from BE? mark notification as Retry payment).
				 */
				case PaymentSuccessful:
				case PaymentFailed:
				{
					var sessionId = ActionParameters.GetString("session_id");

					try
					{
						var paymentLog = await ConfigurationBL.GetPaymentLogEntryAsync(sessionId);

						if (paymentLog == null)
						{
							ExceptionLogger.LogException(
								new CRMException($"The Stripe session id {sessionId} is not valid."));
							return new ProcessActionResult()
							{
								Status = false,
								Data = new
								{
									id = sessionId,
									modalTitle = "Payment error",
									buttonText = "Retry",
									link = string.Empty
								},
								Message = $"The Stripe session id {sessionId} is not valid."
							};
						}

						var stripeSession = await sessionService.GetAsync(sessionId);
						var isSubscription = !string.IsNullOrWhiteSpace(stripeSession.Mode) &&
						                     stripeSession.Mode == StripeSessionModeSubscription;
						var subscriptionEndDate = await GetSubscriptionEndDate(isSubscription, stripeSession);

						// session.PaymentIntent.Status - is null for subscription
						await ConfigurationBL.UpdatePaymentLogEntryAsync(
							stripeSession.PaymentIntent?.Invoice?.Id, // is null for subscription
							stripeSession.PaymentIntent?.Invoice?.Status, //is null for subscription
							stripeSession.SubscriptionId,
							stripeSession.PaymentStatus,
							stripeSession.PaymentMethodTypes?.FirstOrDefault(),
							subscriptionEndDate);

						var websiteUrl = string.Empty;
						if (!string.IsNullOrWhiteSpace(paymentLog.IdListing))
						{
							var websiteData = await PropertyWebsiteBL.GetPropertyWebsiteAsync(paymentLog.IdListing);
							websiteUrl = websiteData?.WebsiteUrl ?? string.Empty;
						}

						var resultSyncedToAffinity = new SyncedToAffinity();
						// if it is a successful subscription payment
						// 1. we need to mark website to be synced to Affinity
						// 2. the user role will be updated in DB (to AgentWebsite), so we need to force update the user's profile data
						if (isSubscription && action == PaymentSuccessful)
						{
                                resultSyncedToAffinity = await AgentWebsiteManagementBL
								.MarkWebsiteToBeSyncedToAffinity(currentUser.IdAppUser);

							DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
							DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
						}

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								id = sessionId,
								modalTitle = action == PaymentSuccessful ? "Payment successful" : "Payment error",
								buttonText = action == PaymentSuccessful ? "Close" : "Retry",
								websiteUrl,
								isSubscription,
								idPaymentType = paymentLog.IdPaymentType,
                                websiteWasMarkedToBeSyncedToAffinity = resultSyncedToAffinity != null ? resultSyncedToAffinity.IdStatus : false,
                                details = resultSyncedToAffinity != null ?  resultSyncedToAffinity.Details : "",
                                errorNo = resultSyncedToAffinity != null ? resultSyncedToAffinity.ErrorNo : "500"
                            },
							Message = action == PaymentSuccessful
								? "<html><body><h1>Thank you for purchasing Agent Website! Your website was marked for synchronization in Affinity.</h1></body></html>"
								: "<html><body><h1>Payment was unsuccessful. You were not charged. The website couldn't be marked for synchronization in Affinity.</h1></body></html>"
						};
					}
					catch (ArgumentException argumentException)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Stripe session id cannot be null or whitespace: {sessionId}.", argumentException));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = sessionId,
								modalTitle = "Payment error",
								buttonText = "Retry",
								link = string.Empty
							},
							Message = $"Session id - {sessionId} - cannot be null or whitespace."
						};
					}
					catch (StripeException stripeException)
					{
						ExceptionLogger.LogException(new CRMException($"Stripe session id is not valid: {sessionId}.",
							stripeException));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = sessionId,
								modalTitle = "Payment error",
								buttonText = "Retry",
								link = string.Empty
							},
							Message = $"Session id - {sessionId} - is not valid."
						};
					}
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

		private static async Task<DateTime?> GetSubscriptionEndDate(bool isSubscription, Session stripeSession)
		{
			if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
			{
				return null;
			}

			var subscriptionService = new SubscriptionService();
			var subscription = await subscriptionService.GetAsync(stripeSession.SubscriptionId);

			return subscription?.CurrentPeriodEnd;
		}
	}
}
