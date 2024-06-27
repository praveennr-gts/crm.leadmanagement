using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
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
	/// Summary description for StripePaymentsHandler
	/// </summary>
	public class StripePaymentsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string CreateFullVelocityCheckoutSession = "CreateFullVelocityCheckoutSession";

		private const string CreatePropertyWebsiteSubscription = "CreatePropertyWebsiteSubscription";
		private const string CreateAgentWebsiteSubscription = "CreateAgentWebsiteSubscription";
		private const string PaymentIntentStatusUpdate = "PaymentIntentStatusUpdate";
		private const string CreateSetupIntent = "CreateSetupIntent";
		private const string SaveUserDefaultPaymentMethod = "SaveUserDefaultPaymentMethod";

		//[HttpGet("/order/success")]
		private const string OrderSuccess = "OrderSuccess";
		private const string OrderCancel = "OrderCancel";
		private const string CancelSubscription = "CancelSubscription";

		public const string StripeSecretApiKeyAgentWebsiteVariableName = "StripeSecretApiKeyPropertyWebsite";
		public const string StripeSecretApiKeyPropertyWebsiteVariableName = "StripeSecretApiKeyPropertyWebsite";

        private const string CheckPromocodeAvailability = "CheckPromocodeAvailability";

        public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		public IAccountBL AccountBL { get; set; }

		public IEnvironmentVariablesBL EnvironmentVariablesBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var settings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();
			var sessionService = new SessionService();

			var currentUser = AuthenticationManager.CurrentUser;
			var hostUrl = string.IsNullOrWhiteSpace(HttpContext.Current.Request.Url.Host) ? currentUser.Website.VelocityWebsiteUrl : HttpContext.Current.Request.Url.Host;

			switch (action)
			{
				case CreateFullVelocityCheckoutSession:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { "card" },
						LineItems = new List<SessionLineItemOptions>
						{
							new SessionLineItemOptions
							{
								Price = settings.StripeSubscriptionFullVelocityPriceId, Quantity = 1
							}
						},
						Mode = "subscription",
						SuccessUrl = $"https://{hostUrl}/DashboardPage?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl = $"https://{hostUrl}/DashboardPage?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};
					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(PaymentType.FullVelocity);
					var stripeSession = await sessionService.CreateAsync(options);
					await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType, null, stripeSession.Id);
					return new ProcessActionResult
					{
						Status = true, Data = new
						{
							sessionId = stripeSession.Id,
							stripeKey = settings.StripePublishableApiKeyPropertyWebsite
						}
					};
				}

				case OrderSuccess:
				case OrderCancel:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
						var sessionId = ActionParameters.GetString("session_id");
					try
					{
						var stripeSession = await sessionService.GetAsync(sessionId);
						var paymentLog = await ConfigurationBL.GetPaymentLogEntryAsync(sessionId);
						if (paymentLog == null)
						{
							ExceptionLogger.LogException(new CRMException($"The Stripe session id {sessionId} is not valid."));
							return new ProcessActionResult
							{
								Status = false, Data = new
								{
									id = sessionId,
									modalTitle = "Payment error",
									buttonText = "Retry",
									link = string.Empty
								},
								Message = $"The Stripe session id {sessionId} is not valid."
							};
						}

						var isSubscription = !string.IsNullOrWhiteSpace(stripeSession.Mode) && stripeSession.Mode == "subscription";
						var subscriptionEndDate = await GetStripeSubscriptionEndDate(isSubscription, stripeSession);
						await ConfigurationBL.UpdatePaymentLogEntryAsync(
							stripeSession.PaymentIntent?.Invoice?.Id,
							stripeSession.PaymentIntent?.Invoice?.Status,
							stripeSession.SubscriptionId,
							stripeSession.PaymentStatus,
							stripeSession.PaymentMethodTypes?.FirstOrDefault(),
							subscriptionEndDate);

						// get monthly plan subscription Id for cancel after successful payment
						// if listing has paid both monthly and annual plan return the monthly subscription Id
						// or otherwise return null
						var monthlyPlanSubscriptionId = action == OrderSuccess ? await ConfigurationBL.GetMonthlyPlanSubscriptionIdForCancelAsync(paymentLog.IdAppUser, paymentLog.IdListing) : string.Empty;

						// cancel the monthly subscription immediately, after successful payment both stripe and DB,
						// if listing has paid status both monthly and annual plan  
						if (action == OrderSuccess && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
						{
							var subscriptionService = new SubscriptionService();
							await subscriptionService.CancelAsync(monthlyPlanSubscriptionId);
							await ConfigurationBL.CancelSubscriptionAsync(monthlyPlanSubscriptionId, DateTime.Now);
						}

						var websiteUrl = string.Empty;
						var isPropertyWebsite = !string.IsNullOrWhiteSpace(paymentLog.IdListing);
						if (isPropertyWebsite)
						{
							var websiteData = await PropertyWebsiteBL.GetPropertyWebsiteAsync(paymentLog.IdListing);
							websiteUrl = websiteData?.WebsiteUrl ?? string.Empty;
						}

						// if it is a successful subscription payment,
						// the user role will be updated in DB (to FullVelocity or AgentWebsite)
						// so we need to force update the user's profile data
						if (isSubscription && action == OrderSuccess)
						{
							DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
							DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
						}

						return new ProcessActionResult
						{
							Status = true, Data = new
							{
								id = sessionId,
								modalTitle = action == OrderSuccess ? "Payment successful" : "Payment error",
								buttonText = action == OrderSuccess ? (!isPropertyWebsite ? "Close" : "View Website") : "Retry",
								link = websiteUrl,
								subscription = isSubscription,
								idPaymentType = paymentLog.IdPaymentType
							},
							Message = GetResponseMessage(action, paymentLog.IdPaymentType, isPropertyWebsite, websiteUrl)
						};
					}
					catch (ArgumentException argumentException)
					{
						ExceptionLogger.LogException(new CRMException($"Stripe session id cannot be null or whitespace: {sessionId}.", argumentException));
						return new ProcessActionResult
						{
							Status = false, Data = new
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
						ExceptionLogger.LogException(new CRMException($"Stripe session id is not valid: {sessionId}.", stripeException));
						return new ProcessActionResult
						{
							Status = false, Data = new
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

				case CancelSubscription:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
						var subscriptionId = ActionParameters.GetString("SubscriptionId") ?? string.Empty;
					if (string.IsNullOrWhiteSpace(subscriptionId))
					{
						return new ProcessActionResult
						{
							Status = false, Message = "No Subscription ID provided."
						};
					}

					var paymentLog = await ConfigurationBL.GetSubscriptionByIdAsync(subscriptionId);
					if (paymentLog == null)
					{
						ExceptionLogger.LogException(new CRMException($"The Stripe subscription id - {subscriptionId} - is not valid."));
						return new ProcessActionResult
						{
							Status = false, Data = new
							{
								id = subscriptionId, message = "Subscription cancel error"
							},
							Message = $"Stripe subscription with id - {subscriptionId} - is not valid."
						};
					}

					var subscriptionService = new SubscriptionService();
					try
					{
						var records = 0;

						// cancel the subscription immediately, if monthly or annual property website,
						// otherwise cancel the subscription when current period end.
						if (paymentLog.IdPaymentType == (int)PaymentType.MonthlyPropertyWebsite || paymentLog.IdPaymentType == (int)PaymentType.AnnualPropertyWebsite)
						{
							var multipleSubscriptions = await ConfigurationBL.GetMultipleSubscriptionsForCancelByIdAsync(subscriptionId);
							foreach (var subscription in multipleSubscriptions)
							{
								await subscriptionService.CancelAsync(subscription.SubscriptionId);
								records = await ConfigurationBL.CancelSubscriptionAsync(subscription.SubscriptionId, DateTime.Now);
							}
						}
						else
						{
							var subscriptionCancelOption = new SubscriptionUpdateOptions { CancelAtPeriodEnd = true };
							var subscription = await subscriptionService.UpdateAsync(subscriptionId, subscriptionCancelOption);
							records = await ConfigurationBL.CancelSubscriptionAsync(subscriptionId, subscription.CurrentPeriodEnd);
						}

						// if it is a successful subscription cancellation,
						// the user role will be updated in DB (to FreeAgent or AgentWebsite)
						// so we need to force update the user's profile data
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
						return new ProcessActionResult
						{
							Status = records > 0,
							Message = records > 0 ? "Subscription canceled successfully." : "Subscription was no canceled."
						};
					}
					catch (StripeException stripeException)
					{
						ExceptionLogger.LogException(new CRMException($"Stripe subscription with id - {subscriptionId} - couldn't be canceled.", stripeException));
						return new ProcessActionResult
						{
							Status = false, Data = new
							{
								id = subscriptionId, message = "Subscription cancel error"
							},
							Message = $"Stripe subscription with id - {subscriptionId} - couldn't be canceled."
						};
					}
					catch (Exception exception)
					{
						ExceptionLogger.LogException(new CRMException($"Exception thrown while canceling subscription - {subscriptionId}.", exception));
						return new ProcessActionResult
						{
							Status = false, Data = new
							{
								id = subscriptionId, message = "Subscription cancel error"
							},
							Message = $"Exception thrown while canceling subscription - {subscriptionId}."
						};
					}
				}

				case CreateAgentWebsiteSubscription:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyAgentWebsiteVariableName);
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");
					var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var promocode = ActionParameters.GetString("promocode");

					try
					{
						var subscriptionCreateResponse = await CreateStripeSubscription(currentUser, subscriptionPlanType, addCustomDomain, addSSLCertificate, null, "default_incomplete", promocode);
						if(subscriptionCreateResponse.Status)
						{
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyAgentWebsite,
									subscriptionId = subscriptionCreateResponse.Subscription.Id,
									paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice.PaymentIntent?.ClientSecret,
									setupItentClientSecret = subscriptionCreateResponse.Subscription.PendingSetupIntent?.ClientSecret,
									displayItems = subscriptionCreateResponse.DisplayItems.ToArray(),
									total = subscriptionCreateResponse.Total,
									paymentMethod = subscriptionCreateResponse.PaymentMethod
								}
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false, Message = subscriptionCreateResponse.Message
                            };
						}
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to create subscription.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed to create subscription."
						};
					}
				}

				case CreatePropertyWebsiteSubscription:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");
					var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
					var promocode = ActionParameters.GetString("promocode");

					try
					{
						var subscriptionCreateResponse = await CreateStripeSubscription(currentUser, subscriptionPlanType, addCustomDomain, addSSLCertificate, idListing, "default_incomplete", promocode);
						if(subscriptionCreateResponse.Status)
						{
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyPropertyWebsite,
									subscriptionId = subscriptionCreateResponse.Subscription.Id,
									paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice.PaymentIntent?.ClientSecret,
									setupItentClientSecret = subscriptionCreateResponse.Subscription.PendingSetupIntent?.ClientSecret,
									displayItems = subscriptionCreateResponse.DisplayItems.ToArray(),
									total = subscriptionCreateResponse.Total,
									paymentMethod = subscriptionCreateResponse.PaymentMethod
								}
							};
						}
						else
						{
							return new ProcessActionResult
							{
								Status = false, Message = subscriptionCreateResponse.Message
                            };
						}
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to create subscription.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed to create subscription."
						};
					}
				}

				case CreateSetupIntent:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
					var customer = await CreateOrRetrieveStripeCustomer(currentUser);
					var options = new SetupIntentCreateOptions
					{
						Customer = customer.Id,
						AutomaticPaymentMethods = new SetupIntentAutomaticPaymentMethodsOptions
						{
							Enabled = true
						}
					};
					var service = new SetupIntentService();
					try
					{
						var setupIntent = await service.CreateAsync(options);
						return new ProcessActionResult
						{
							Status = true, Data = new
							{
								stripeKey = settings.StripePublishableApiKeyPropertyWebsite,
								setupItentClientSecret = setupIntent.ClientSecret,
								customerId = setupIntent.CustomerId
							}
						};
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to create setup intent.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed to create setup intent."
						};
					}
				}

				case SaveUserDefaultPaymentMethod:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
					var paymentMethod = ActionParameters.GetString("paymentMethod");
					try
					{
						await UpdateStripeCustomerDefaultPaymentMethod(currentUser, paymentMethod);
						return new ProcessActionResult
						{
							Status = true, Message = "Saved default payment method."
						};
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to save default payment method.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed to save default payment method."
						};
					}
				}

				// FE calls this action for update the status, after confirm payment on stripe using stripe.js - before this call, status was incomplete
				case PaymentIntentStatusUpdate:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
					var subscriptionId = ActionParameters.GetString("subscriptionId");
					var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;

					try
					{
						var subscriptionService = new SubscriptionService();
						var subscription = await subscriptionService.GetAsync(subscriptionId);

						var paymentLog = await ConfigurationBL.GetSubscriptionByIdAsync(subscriptionId);
						if (paymentLog == null)
						{
							ExceptionLogger.LogException(new CRMException($"The Stripe subscription id {subscriptionId} is not valid."));
							return new ProcessActionResult
							{
								Status = false, Data = new
								{
									id = subscriptionId,
									modalTitle = "Payment error",
									buttonText = "Retry",
									link = string.Empty
								},
								Message = $"The Stripe subscription id {subscriptionId} is not valid."
							};
						}

						await ConfigurationBL.UpdatePaymentLogEntryAsync(
							subscription.LatestInvoice?.PaymentIntent?.Invoice?.Id,
							subscription.LatestInvoice?.PaymentIntent?.Invoice?.Status,
							subscription.Id,
							subscription.Status == "active" ? "paid" : subscription.Status,
							subscription.LatestInvoice?.PaymentIntent?.PaymentMethodTypes?.FirstOrDefault(),
							subscription.CurrentPeriodEnd);

						var websiteUrl = string.Empty;
						var isPropertyWebsite = !string.IsNullOrWhiteSpace(paymentLog.IdListing);
						if (isPropertyWebsite)
						{
							var websiteData = await PropertyWebsiteBL.GetPropertyWebsiteAsync(paymentLog.IdListing);
							websiteUrl = websiteData?.WebsiteUrl ?? string.Empty;
						}

						// if it is a successful subscription payment
						// 1. we need to save default payment method in DB
						// 2. the user role will be updated in DB (to AgentWebsite), so we need to force update the user's profile data
						if (subscription.Status == "active")
						{
							await UpdateStripeCustomerDefaultPaymentMethod(currentUser, subscription.DefaultPaymentMethodId);
						}

						// get monthly plan subscription Id for cancel after successful payment
						// if subscription has paid both monthly and annual plan return the monthly subscription Id
						// or otherwise return null
						var monthlyPlanSubscriptionId = subscription.Status == "active" ? await ConfigurationBL.GetMonthlyPlanSubscriptionIdForCancelAsync(paymentLog.IdAppUser, paymentLog.IdListing) : string.Empty;

						// cancel the monthly subscription immediately, after successful payment both stripe and DB,
						// if subscription has paid status both monthly and annual plan  
						if (subscription.Status == "active" && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
						{
							await subscriptionService.CancelAsync(monthlyPlanSubscriptionId);
							await ConfigurationBL.CancelSubscriptionAsync(monthlyPlanSubscriptionId, DateTime.Now);
						}

						// if various interval(month and year) items chosen, this CreateStripeSubscription method
						// call again based on FE given input params,
						// domainType is custom domain or addSSLCertificate is true.
						if (addCustomDomain || addSSLCertificate)
						{
							await CreateStripeSubscription(currentUser, null, addCustomDomain, addSSLCertificate, paymentLog.IdListing, null, null);
						}

						return new ProcessActionResult
						{
							Status = true, Data = new
							{
								id = subscriptionId,
								modalTitle = subscription.Status == "active" ? "Payment successful" : "Payment error",
								buttonText = subscription.Status == "active" ? (!isPropertyWebsite ? "Close" : "View Website") : "Retry",
								link = websiteUrl,
								subscription = true,
								idPaymentType = paymentLog.IdPaymentType
							},
							Message = GetResponseMessage(action, paymentLog.IdPaymentType, isPropertyWebsite, websiteUrl)
						};
					}
					catch (ArgumentException argumentException)
					{
						ExceptionLogger.LogException(new CRMException($"Stripe subscription id cannot be null or whitespace: {subscriptionId}.", argumentException));
						return new ProcessActionResult
						{
							Status = false, Data = new
							{
								id = subscriptionId,
								modalTitle = "Payment error",
								buttonText = "Retry",
								link = string.Empty
							},
							Message = $"subscription id - {subscriptionId} - cannot be null or whitespace."
						};
					}
					catch (StripeException stripeException)
					{
						ExceptionLogger.LogException(new CRMException($"Stripe subscription id is not valid: {subscriptionId}.", stripeException));
						return new ProcessActionResult
						{
							Status = false, Data = new
							{
								id = subscriptionId,
								modalTitle = "Payment error",
								buttonText = "Retry",
								link = string.Empty
							},
							Message = $"subscription id - {subscriptionId} - is not valid."
						};
					}
				}

				case CheckPromocodeAvailability:
                {
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
					StripeSecretApiKeyPropertyWebsiteVariableName);
					try
					{
						return new ProcessActionResult
						{
							Status = CheckAndGetPromocode(currentUser, ActionParameters.GetString("promocode")) == null ? false : true,
                        };
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to check promocode availability.", exception));
						return new ProcessActionResult
						{
							Status = false
						};
					}                        
                }

                default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

        private async Task<string> CheckAndGetPromocode(ApplicationUser currentUser, string promocode)
        {
            var stripecustomer = new Customer();
			
            // Get promocode
            var promotionCodes = await GetPromoCodes(promocode);
            bool isValidPromocode = promotionCodes != null && promotionCodes.Any();

            if (isValidPromocode) // To check promocode and Coupon is Active.
            {
				isValidPromocode = promotionCodes.Where(p => p.Active == true && p.Coupon.Valid == true).Any();
            }

            if (isValidPromocode) // To check promocode is eligible for a customer.
            {
				stripecustomer = await CreateOrRetrieveStripeCustomer(currentUser);
                isValidPromocode = promotionCodes.Where(p => p.CustomerId == null
                || p.CustomerId == stripecustomer.Id).Any();
            }

            if (isValidPromocode) // To check promocode is eligible for customer's first time transaction.
            {
				var paymentIntentListOptions = new PaymentIntentListOptions { Customer = stripecustomer.Id, Limit = 1 };
				var paymentIntentService = new PaymentIntentService();
				StripeList<PaymentIntent> paymentIntents = paymentIntentService.List(paymentIntentListOptions);
				isValidPromocode = promotionCodes.Where(p => p.Restrictions.FirstTimeTransaction == false
				|| !paymentIntents.Any()).Any();
			}
            return isValidPromocode ? promotionCodes.FirstOrDefault().Id : null;

        }

        private async Task<SubscriptionCreateResponse> CreateStripeSubscription(ApplicationUser currentUser, int? subscriptionPlanType, bool addCustomDomain, bool addSSLCertificate, string idListing, string paymentBehavior, string promocode)
		{
			if (!string.IsNullOrWhiteSpace(promocode) && CheckAndGetPromocode(currentUser, promocode) == null)
			{
                return new SubscriptionCreateResponse
                {                    
                    Status = false,
					Message = "Invalid promocode"
                };
            }
			// if idListing is not IsNullOrWhiteSpace, it's a property website, else agent website
			var isPropertyWebsite = !string.IsNullOrWhiteSpace(idListing);
			var prodCustomDom = isPropertyWebsite ? PaymentType.PropertyWebsiteCustomDomain : PaymentType.AgentWebsiteCustomDomain;
			var prodSSLCert = isPropertyWebsite ? PaymentType.PropertyWebsiteSSLCertificate : PaymentType.AgentWebsiteSSLCertificate;

			// if user chooses Monthly plan, it's true, else false.
			var isMonSub = subscriptionPlanType == (int)SubscriptionPlanType.Monthly;
			var prodMonPayType = isPropertyWebsite ? PaymentType.MonthlyPropertyWebsite : PaymentType.MonthlyAgentWebsite;
			var prodAnnPayType = isPropertyWebsite ? PaymentType.AnnualPropertyWebsite : PaymentType.AnnualAgentWebsite;
			var prodSubPayType = isMonSub ? prodMonPayType : prodAnnPayType;

			// if user chooses various interval(month and year) items it's true, else false.
			var isVariousIntervalItems = isMonSub && (addCustomDomain || addSSLCertificate);

			// Create or retrieve a customer
			// If customerId exists for current user retrieve customer, else create a stripe customer for current user and save CustomerId in DB.
			var customer = await CreateOrRetrieveStripeCustomer(currentUser);

			var subscriptionItems = new List<SubscriptionItemOptions>();
			var displayItems = new Dictionary<string, long>();
			long total = 0;

			// Create monthly/annual propertywebsite/agentwebsite
			var stripePlanPayment = new StripePayment();
			if (subscriptionPlanType != null && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync((int)prodSubPayType, currentUser.IdAppUser, idListing))
			{
				stripePlanPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(prodSubPayType);
				subscriptionItems.Add(new SubscriptionItemOptions { Price = stripePlanPayment.StripePriceId });

				displayItems.Add(stripePlanPayment.DisplayName, stripePlanPayment.Cost);
				total += stripePlanPayment.Cost;
			}

			// A custom domain add for purchase, if user chooses custom domain and it's not purchased yet.
			addCustomDomain = addCustomDomain && (!isPropertyWebsite || !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteCustomDomain, currentUser.IdAppUser, idListing));
			if (addCustomDomain)
			{
				var customDomainPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(prodCustomDom);
				if (!isVariousIntervalItems)
				{
					subscriptionItems.Add(new SubscriptionItemOptions { Price = customDomainPayment.StripePriceId });
				}

				displayItems.Add(customDomainPayment.DisplayName, customDomainPayment.Cost);
				total += customDomainPayment.Cost;
			}

			// A SSLCertificate add for purchase, if user chooses SSLCertificate and it's not purchased yet.
			addSSLCertificate = addSSLCertificate && (!isPropertyWebsite || !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.PropertyWebsiteSSLCertificate, currentUser.IdAppUser, idListing));
			if (addSSLCertificate)
			{
				var sslPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(prodSSLCert);
				if (!isVariousIntervalItems)
				{
					subscriptionItems.Add(new SubscriptionItemOptions { Price = sslPayment.StripePriceId });
				}

				displayItems.Add(sslPayment.DisplayName, sslPayment.Cost);
				total += sslPayment.Cost;
			}			

            // Create the subscription
            // Note: we're expanding the Subscription's latest invoice and that invoice's payment_intent so we can pass it to the front end to confirm the payment
            var subscriptionOptions = new SubscriptionCreateOptions
			{
				Customer = customer.Id,
				Items = subscriptionItems,
				/* Automatically save the payment method to the subscription when the first payment is successful. */
				PaymentSettings = customer.InvoiceSettings.DefaultPaymentMethodId == null ? new SubscriptionPaymentSettingsOptions { SaveDefaultPaymentMethod = "on_subscription" } : null,
				PaymentBehavior = paymentBehavior,
				PromotionCode = await CheckAndGetPromocode(currentUser, promocode)
            };			
			subscriptionOptions.AddExpand("latest_invoice.payment_intent");
			subscriptionOptions.AddExpand("pending_setup_intent");
			var subscriptionService = new SubscriptionService();
			var subscription = await subscriptionService.CreateAsync(subscriptionOptions);

			// Create monthly/annual propertywebsite/agentwebsite            
			if (subscriptionPlanType != null && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync((int)prodSubPayType, currentUser.IdAppUser, idListing))
			{
				await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePlanPayment.IdPaymentType, idListing, subscription.Id);
			}

			//To add customDomain payment in Payments_Logs table, if user chooses custom domain and it's not purchased yet.
			if (addCustomDomain && !isVariousIntervalItems)
			{
				await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodCustomDom, idListing, subscription.Id);
			}

			//To add SSLCertificate payment in Payments_Logs table, if user chooses SSLCertificate and it's not purchased yet.
			if (addSSLCertificate && !isVariousIntervalItems)
			{
				await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)prodSSLCert, idListing, subscription.Id);
			}

			if (subscription.Status == "active")
			{
				await ConfigurationBL.UpdatePaymentLogEntryAsync(subscription.LatestInvoice?.PaymentIntent?.Invoice?.Id,
					subscription.LatestInvoice?.PaymentIntent?.Invoice?.Status, subscription.Id, "paid",
					subscription.LatestInvoice?.PaymentIntent?.PaymentMethodTypes?.FirstOrDefault(),
					subscription.CurrentPeriodEnd);
			}

			return new SubscriptionCreateResponse
			{
				Subscription = subscription,
				DisplayItems = displayItems,
				Total = total,
				PaymentMethod = customer.InvoiceSettings.DefaultPaymentMethodId,
				Status = true,
			};
		}

		private async Task<Customer> CreateOrRetrieveStripeCustomer(ApplicationUser currentUser)
		{
			var customerService = new CustomerService();

			// if customer exists in Stripe, for current user, retrieve it
			if (!string.IsNullOrWhiteSpace(currentUser.StripeCustomerId))
			{
				return await customerService.GetAsync(currentUser.StripeCustomerId);
			}

			// create customer in Stripe, for current user
			var customerCreateOptions = new CustomerCreateOptions
			{
				Email = currentUser.Email,
				Name = currentUser.Name,
				Metadata = new Dictionary<string, string> { { "IdAppUser", currentUser.IdAppUser.ToString() } }
			};
			var customer = await customerService.CreateAsync(customerCreateOptions);

			// save StripeCustomerId in our DB
			await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token, stripeCustomerId: customer.Id);
			DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
			DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;

			return customer;
		}

		private static async Task UpdateStripeCustomerDefaultPaymentMethod(ApplicationUser currentUser, string paymentMethod)
		{
			if (string.IsNullOrWhiteSpace(paymentMethod)) { return; }

			// Update customer default_payment_method on stripe
			var customerService = new CustomerService();
			var options = new CustomerUpdateOptions { InvoiceSettings = new CustomerInvoiceSettingsOptions { DefaultPaymentMethod = paymentMethod } };
			await customerService.UpdateAsync(currentUser.StripeCustomerId, options);

			// TODO: Is this necessary?
			// Save user default_payment_method on DB
			//await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token, stripeDefaultPaymentMethodId: paymentMethod);
			//DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
			//DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
			//currentUser = AuthenticationManager.CurrentUser;
		}

		private static async Task<DateTime?> GetStripeSubscriptionEndDate(bool isSubscription, Session stripeSession)
		{
			if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
			{
				return null;
			}

			var subscriptionService = new SubscriptionService();
			var subscription = await subscriptionService.GetAsync(stripeSession.SubscriptionId);

			return subscription?.CurrentPeriodEnd;
		}

		private static string GetResponseMessage(string action, int idPaymentType, bool isPropertyWebsite, string websiteUrl)
		{
			if (action != OrderSuccess)
			{
				return "<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>";
			}

			if (isPropertyWebsite)
			{
				return $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: {websiteUrl}</h1></body></html>";
			}

			switch (idPaymentType)
			{
				case (int)PaymentType.FullVelocity:
					return "<html><body><h1>Thank you for purchasing Velocity CRM!</h1></body></html>";
				case (int)PaymentType.AgentWebsiteCustomDomain:
				case (int)PaymentType.PropertyWebsiteCustomDomain:
					return "<html><body><h1>Thank you for purchasing Custom Domain!</h1></body></html>";
				case (int)PaymentType.PropertyWebsiteSSLCertificate:
				case (int)PaymentType.AgentWebsiteSSLCertificate:
					return "<html><body><h1>Thank you for purchasing SSL Certificate!</h1></body></html>";
				default:
					return "<html><body><h1>Thank you for purchasing Agent Website!</h1></body></html>";
			}
		}

        private async Task<StripeList<PromotionCode>> GetPromoCodes(string promocode)
        {
            if (string.IsNullOrWhiteSpace(promocode))
            {
                return null;
            }
            var options = new PromotionCodeListOptions { Code = promocode, Limit = 1 };
            var service = new PromotionCodeService();
            StripeList<PromotionCode> promoCodes = await service.ListAsync(options);
            return promoCodes;
        }
    }
}
