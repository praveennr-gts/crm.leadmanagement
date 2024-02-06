using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.WebsiteSettings;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using LeadManagement.ajax;
using LeadManagement.Utilities;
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
		private const string CreatePropertyWebsiteCheckoutSession = "CreatePropertyWebsiteCheckoutSession";
		private const string CreateAgentWebsiteCheckoutSession = "CreateAgentWebsiteCheckoutSession";
		private const string CreateFullVelocityCheckoutSession = "CreateFullVelocityCheckoutSession";
        private const string BuyCustomDomainCheckoutSession = "BuyCustomDomainCheckoutSession";
        private const string BuySSLcertificateCheckoutSession = "BuySSLcertificateCheckoutSession"; 
		
        private const string CreatePropertyWebsiteSubscription = "CreatePropertyWebsiteSubscription";
        private const string CreateAgentWebsiteSubscription = "CreateAgentWebsiteSubscription";        
        private const string PaymentIntentStatusUpdate = "PaymentIntentStatusUpdate";       
        private const string CreateSetupIntent = "CreateSetupIntent";        
        private const string SaveUserDefaultPaymentMethod = "SaveUserDefaultPaymentMethod";

        //[HttpGet("/order/success")]
        private const string OrderSuccess = "OrderSuccess";
		private const string OrderCancel = "OrderCancel";
		private const string CancelSubscription = "CancelSubscription";        

        private const string CardPaymentMethodType = "card";
		private const string USDCurrency = "usd";
		private const string StripeSessionModePayment = "payment";
		private const string StripeSessionModeSubscription = "subscription";

        public IApplicationUserProvider ApplicationUserProvider { get; set; }

        public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

        public IAccountBL AccountBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var settings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();
			StripeConfiguration.ApiKey = settings.StripeSecretApiKey;
			var stripePublishableApiKey = settings.StripePublishableApiKey;
			var sessionService = new SessionService();            

            var currentUser = AuthenticationManager.CurrentUser;
			var hostUrl = string.IsNullOrWhiteSpace(HttpContext.Current.Request.Url.Host)
				? currentUser.Website.VelocityWebsiteUrl
				: HttpContext.Current.Request.Url.Host;

			switch (action)
			{
				case CreatePropertyWebsiteCheckoutSession:
                    {
                        var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType") ?? (int)SubscriptionPlanType.Annual;
                        var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
                        var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
                        var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
                        var callbackPage = ActionParameters.GetString("callbackPage") ?? string.Empty;

                        // if isUpdate is true update, else create
                        var isUpdate = ActionParameters.GetBoolOrNull("isUpdate") ?? false;

                        Session stripeSession = await InitializeStripeSession(settings, sessionService, currentUser.IdAppUser,
							hostUrl, subscriptionPlanType, addCustomDomain, addSSLCertificate, idListing, callbackPage, isUpdate);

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

                case CreateAgentWebsiteCheckoutSession:
				{
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType") ?? (int)SubscriptionPlanType.Annual;
                    var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
                    var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false; 

                    // if isUpdate is true update, else create
                    var isUpdate = ActionParameters.GetBoolOrNull("isUpdate") ?? false;

                    Session stripeSession = await InitializeStripeSession(settings, sessionService, currentUser.IdAppUser,
							hostUrl, subscriptionPlanType, addCustomDomain, addSSLCertificate, null, null, isUpdate);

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

				case CreateFullVelocityCheckoutSession:
				{
					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = new List<SessionLineItemOptions>
						{
							new SessionLineItemOptions
							{
								Price = settings.StripeSubscriptionFullVelocityPriceId,
								Quantity = 1
							}
						},
						Mode = StripeSessionModeSubscription,
						SuccessUrl =
							$"https://{hostUrl}/DashboardPage?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl =
							$"https://{hostUrl}/DashboardPage?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.FullVelocity);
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

				case BuyCustomDomainCheckoutSession:
				{
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var redirectURL = $"https://{hostUrl}/AgentWebsitePage";

					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.AgentWebsiteCustomDomain);

					var lineItems = new List<SessionLineItemOptions>
					{
						new SessionLineItemOptions
						{
							PriceData = new SessionLineItemPriceDataOptions
							{
								UnitAmount = stripePayment.Cost * 100,
								Currency = USDCurrency,
								ProductData = new SessionLineItemPriceDataProductDataOptions
								{
									Name = !string.IsNullOrWhiteSpace(stripePayment.DisplayName)
										? stripePayment.DisplayName
										: "Custom Domain"
                                }
							},
							Quantity = 1
						}
					};

					if (addSSLCertificate)
					{
						lineItems.Add(new SessionLineItemOptions //SSL Certificate
						{
							Price = settings.StripeSSLCertificatePriceId,
							Quantity = 1
						});
					}

					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = lineItems,
						Mode = StripeSessionModePayment,
						SuccessUrl = $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl = $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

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

				case BuySSLcertificateCheckoutSession:
				{
					var redirectURL = $"https://{hostUrl}/AgentWebsitePage";

					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.AgentWebsiteSSLCertificate);

					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = new List<SessionLineItemOptions> 
						{
							new SessionLineItemOptions
							{
								Price = settings.StripeSSLCertificatePriceId,
								Quantity = 1
							}
						},
						Mode = StripeSessionModePayment,
						SuccessUrl = $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl = $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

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

				case OrderSuccess:
				case OrderCancel:
				{
					var sessionId = ActionParameters.GetString("session_id");

					try
					{
						var stripeSession = await sessionService.GetAsync(sessionId);
						var paymentLog = await ConfigurationBL.GetPaymentLogEntryAsync(sessionId);

						if (paymentLog == null)
						{
							ExceptionLogger.LogException(new CRMException(
								$"The Stripe session id {sessionId} is not valid."));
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

						var isSubscription = !string.IsNullOrWhiteSpace(stripeSession.Mode) &&
						                     stripeSession.Mode == StripeSessionModeSubscription;
						var subscriptionEndDate = await GetSubscriptionEndDate(isSubscription, stripeSession);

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
						var monthlyPlanSubscriptionId = action == OrderSuccess
							? await ConfigurationBL.GetMonthlyPlanSubscriptionIdForCancelAsync(
								paymentLog.IdAppUser, paymentLog.IdListing)
							: string.Empty;

						// cancel the monthly subscription immediately, after succesful payment both stripe and DB,
						// if listing has paid status both monthly and annual plan  
						if (action == OrderSuccess && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
						{
							var subscriptionService = new SubscriptionService();
							await subscriptionService.CancelAsync(monthlyPlanSubscriptionId);
							await ConfigurationBL.CancelSubscriptionAsync(monthlyPlanSubscriptionId,
								DateTime.Now);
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
							Status = true,
							Data = new
							{
								id = sessionId,
								modalTitle = action == OrderSuccess ? "Payment successful" : "Payment error",
								buttonText = action == OrderSuccess
									? (!isPropertyWebsite ? "Close" : "View Website")
									: "Retry",
								link = websiteUrl,
								subscription = isSubscription,
								idPaymentType = paymentLog.IdPaymentType
							},
                            Message = GetResponseMessage(action, paymentLog.IdPaymentType, isPropertyWebsite, websiteUrl)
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

				case CancelSubscription:
				{
					var subscriptionId = ActionParameters.GetString("SubscriptionId") ?? string.Empty;					
					if (string.IsNullOrWhiteSpace(subscriptionId))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "No Subscription ID provided."
						};
					}

					var paymentLog = await ConfigurationBL.GetSubscriptionByIdAsync(subscriptionId);
					if (paymentLog == null)
					{
						ExceptionLogger.LogException(new CRMException(
							$"The Stripe subscription id - {subscriptionId} - is not valid."));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = subscriptionId,
								message = "Subscription cancel error"
							},
							Message = $"Stripe subscription with id - {subscriptionId} - is not valid."
						};
					}

					var subscriptionService = new SubscriptionService();

					try
					{
						int records = 0;
                        // cancel the subscription immediately, if monthly or annual property website,
                        // otherwise cancel the subscription when current period end.
                        if (paymentLog.IdPaymentType == (int)PaymentType.MonthlyPropertyWebsite
							|| paymentLog.IdPaymentType == (int)PaymentType.AnnualPropertyWebsite)
						{
							var multipleSubscriptions = await ConfigurationBL.GetMultipleSubscriptionsForCancelByIdAsync(subscriptionId);
							foreach (var subscription in multipleSubscriptions)
							{
                               await subscriptionService.CancelAsync(subscription.SubscriptionId);
                               records = await ConfigurationBL.CancelSubscriptionAsync(subscription.SubscriptionId,
										DateTime.Now);
                            }
						}
						else
						{
							var subscriptionCancelOption = new SubscriptionUpdateOptions { CancelAtPeriodEnd = true };
							var subscription = await subscriptionService.UpdateAsync(subscriptionId,
								subscriptionCancelOption);
							records = await ConfigurationBL.CancelSubscriptionAsync(subscriptionId,
								subscription.CurrentPeriodEnd);
						}


						// if it is a successful subscription cancellation,
						// the user role will be updated in DB (to FreeAgent or AgentWebsite)
						// so we need to force update the user's profile data
						DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
						DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;

						return new ProcessActionResult
						{
							Status = records > 0,
							Message = records > 0
								? "Subscription canceled successfully."
								: "Subscription was no canceled."
						};
					}
					catch (StripeException stripeException)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Stripe subscription with id - {subscriptionId} - couldn't be canceled.",
							stripeException));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = subscriptionId,
								message = "Subscription cancel error"
							},
							Message = $"Stripe subscription with id - {subscriptionId} - couldn't be canceled."
						};
					}
					catch (Exception exception)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Exception thrown while canceling subscription - {subscriptionId}.", exception));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = subscriptionId,
								message = "Subscription cancel error"
							},
							Message = $"Exception thrown while canceling subscription - {subscriptionId}."
						};
                    }
                }				
					
				case CreateAgentWebsiteSubscription:
				{
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");
                    var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
                    var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;                   
					
                    try
                    {
                        var subscriptionCreateResponse = await CreateStripeSubscription(currentUser,
							subscriptionPlanType, addCustomDomain, addSSLCertificate, null, "default_incomplete");
							return new ProcessActionResult
							{
								Status = true,
								Data = new
								{
									stripeKey = stripePublishableApiKey,
                                    subscriptionId = subscriptionCreateResponse.Subscription.Id,
                                    paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice.PaymentIntent.ClientSecret,
                                    displayItems = subscriptionCreateResponse.DisplayItems.ToArray(),
                                    total = subscriptionCreateResponse.Total,
                                    paymentMethod = subscriptionCreateResponse.PaymentMethod,
                                }
						};
                    }
                    catch (StripeException exception)
                    {                        
						ExceptionLogger.LogException(new CRMException(
							$"Failed to create subscription.", exception));
						return new ProcessActionResult
                        {
							Status = false,
                            Message = $"Failed to create subscription."
                        };
                    }
				}

				case CreatePropertyWebsiteSubscription:
				{
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");
                    var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
                    var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
                    var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
					
                    try
                    {
                        var subscriptionCreateResponse = await CreateStripeSubscription(currentUser,
							subscriptionPlanType, addCustomDomain, addSSLCertificate, idListing, "default_incomplete");                    
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
                                stripeKey = stripePublishableApiKey,
                                subscriptionId = subscriptionCreateResponse.Subscription.Id,
                                paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice.PaymentIntent.ClientSecret,
								displayItems = subscriptionCreateResponse.DisplayItems.ToArray(),
								total = subscriptionCreateResponse.Total,
                                paymentMethod = subscriptionCreateResponse.PaymentMethod,
                            }
						};
                    }
                    catch (StripeException exception)
                    {                        
						ExceptionLogger.LogException(new CRMException(
							$"Failed to create subscription.", exception));
						return new ProcessActionResult
                        {
							Status = false,
                            Message = $"Failed to create subscription."
                        };
                    }
				}

				case CreateSetupIntent:
				{
					var customer = await CreateOrRetrieveStripeCustomer(currentUser);
                    var options = new SetupIntentCreateOptions
					{
						Customer = customer.Id,
                        AutomaticPaymentMethods = new SetupIntentAutomaticPaymentMethodsOptions
						{
							Enabled = true,
						},
					};
                    var service = new SetupIntentService();
                    try
                    {
                        var setupIntent = service.Create(options);                        
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
                                stripeKey = stripePublishableApiKey,
                                setupItentClientSecret = setupIntent.ClientSecret,
                                customerId = setupIntent.CustomerId,
                            }
						};
                    }
                    catch (StripeException exception)
                    {                        
						ExceptionLogger.LogException(new CRMException(
							$"Failed to create setup intent.", exception));
						return new ProcessActionResult
                        {
							Status = false,
                            Message = $"Failed to create setup intent."
                        };
                    }
				}

				case SaveUserDefaultPaymentMethod:
				{
					var paymentMethod = ActionParameters.GetString("paymentMethod");					
					try
					{						
						await UpdateCustomerDefaultPaymentMethod(currentUser, paymentMethod);
						return new ProcessActionResult
						{
							Status = true,
							Message = "Saved default payment method.",
						};
					}
					catch (StripeException exception)
                    {                        
						ExceptionLogger.LogException(new CRMException(
							$"Failed to save default payment method.", exception));
						return new ProcessActionResult
                        {
							Status = false,
                            Message = $"Failed to save default payment method."
                        };
                    }
				}

                // FE calls this action for update the status, after confirm payment on stripe using stripe.js. 
				// before this call, status was incomplete.
                case PaymentIntentStatusUpdate: 
                {
					var subscriptionId = ActionParameters.GetString("subscriptionId");					
                    var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
                    var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;                    

					try
					{
						SubscriptionService subscriptionService = new SubscriptionService();
                        var subscription = await subscriptionService.GetAsync(subscriptionId);
						var paymentLog = await ConfigurationBL.GetSubscriptionByIdAsync(subscriptionId);

						if (paymentLog == null)
						{
							ExceptionLogger.LogException(new CRMException(
								$"The Stripe subscription id {subscriptionId} is not valid."));
							return new ProcessActionResult()
							{
								Status = false,
								Data = new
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
							await UpdateCustomerDefaultPaymentMethod(currentUser, subscription.DefaultPaymentMethodId);	
						}
						
						// get monthly plan subscription Id for cancel after successful payment
						// if subscription has paid both monthly and annual plan return the monthly subscription Id
						// or otherwise return null
						var monthlyPlanSubscriptionId = subscription.Status == "active"
                            ? await ConfigurationBL.GetMonthlyPlanSubscriptionIdForCancelAsync(
								paymentLog.IdAppUser, paymentLog.IdListing)
							: string.Empty;

						// cancel the monthly subscription immediately, after succesful payment both stripe and DB,
						// if subscription has paid status both monthly and annual plan  
						if (subscription.Status == "active" && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
						{							
							await subscriptionService.CancelAsync(monthlyPlanSubscriptionId);
							await ConfigurationBL.CancelSubscriptionAsync(monthlyPlanSubscriptionId,
								DateTime.Now);
						}

						// if various interval(month and year) items choosed, this CreateStripeSubscription method
						// call again based on FE given input params,
						// domainType is custom domain or addSSLCertificate is true.
						if(addCustomDomain || addSSLCertificate)
						{
							var subscriptionCreateResponse = await CreateStripeSubscription(currentUser,
							null, addCustomDomain, addSSLCertificate, paymentLog.IdListing, null);
						}
						
						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								id = subscriptionId,
								modalTitle = subscription.Status == "active" ? "Payment successful" : "Payment error",
								buttonText = subscription.Status == "active"
                                    ? (!isPropertyWebsite ? "Close" : "View Website")
									: "Retry",
								link = websiteUrl,
								subscription = true,
								idPaymentType = paymentLog.IdPaymentType
							},
                            Message = GetResponseMessage(action, paymentLog.IdPaymentType, isPropertyWebsite, websiteUrl)
                        };
					}
					catch (ArgumentException argumentException)
					{
						ExceptionLogger.LogException(new CRMException(
							$"Stripe subscription id cannot be null or whitespace: {subscriptionId}.", argumentException));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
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
						ExceptionLogger.LogException(new CRMException($"Stripe subscription id is not valid: {subscriptionId}.",
							stripeException));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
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

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

        private async Task<Session> InitializeStripeSession(SiteSettings settings, 
			SessionService sessionService, int idAppUser, 
			string hostUrl, int subscriptionPlanType, bool addCustomDomain, bool addSSLCertificate, 
			string idListing, string callbackPage, bool isUpdate)
        {
            // if idListing is not IsNullOrWhiteSpace, it's a property website, else agent website
            var isPropertyWebsite = !string.IsNullOrWhiteSpace(idListing);

            // Property website redirectURL
            var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
                ? $"https://{hostUrl}/DashboardPage"
                : $"https://{hostUrl}/ListingDetailPage/{idListing}";

            // if isPropertyWebsite is true, property website redirectURL otherwise agent website redirectURL
            redirectURL = isPropertyWebsite ? redirectURL : $"https://{hostUrl}/AgentWebsitePage";

            var stripePayment = new StripePayment();
            var lineItems = new List<SessionLineItemOptions>();
            var isMonthlySub = subscriptionPlanType == (int)SubscriptionPlanType.Monthly;

            // a subscription plan is upgrade, if current plan is Monthly and the chosen plan is Annual.
            // otherwise no upgrade, if current and chosen plan is same and no current plan.
            var isUpgradePlan = await ConfigurationBL.CheckSubscriptionPlanAsUpgradeAsync(subscriptionPlanType,
                idAppUser, idListing);

            // If create property website Annual or Monthly
            // or if upgrade monthly to Annual.
            if (!isUpdate || isUpgradePlan)
            {
                stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(isMonthlySub
                    ? isPropertyWebsite ? PaymentType.MonthlyPropertyWebsite : PaymentType.MonthlyAgentWebsite
                    : isPropertyWebsite ? PaymentType.AnnualPropertyWebsite : PaymentType.AnnualAgentWebsite);

                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = stripePayment.Cost * 100,
                        Currency = USDCurrency,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = (!string.IsNullOrWhiteSpace(stripePayment.DisplayName)
                                ? stripePayment.DisplayName
                                    : isMonthlySub ? isPropertyWebsite ? "Monthly Property Website" : "Monthly Agent Website"
                                        : isPropertyWebsite ? "Annual Property Website" : "Annual Agent Website") + " " + idListing,
                            Images = new List<string> { settings.StripeImageUrl }
                        },
                        Recurring = new SessionLineItemPriceDataRecurringOptions
                        {
                            Interval = isMonthlySub ? "month" : "year",
                            IntervalCount = 1
                        }
                    },
                    Quantity = 1
                });
            }

            // A custom domain add for purchase, if user chooses custom domain and it's not purchased yet.
            if (addCustomDomain && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
                    isPropertyWebsite ? (int)PaymentType.PropertyWebsiteCustomDomain : (int)PaymentType.AgentWebsiteCustomDomain, idAppUser, idListing))
            {
                var customDomainPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                isPropertyWebsite ? PaymentType.PropertyWebsiteCustomDomain : PaymentType.AgentWebsiteCustomDomain);

                lineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = customDomainPayment.Cost * 100,
                        Currency = USDCurrency,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = !string.IsNullOrWhiteSpace(customDomainPayment.DisplayName)
                                ? customDomainPayment.DisplayName
                                : "Custom Domain"
                        }
                    },
                    Quantity = 1
                });
            }

            // A SSLCertificate add for purchase, if user chooses SSLCertificate and it's not purchased yet.
            if (addSSLCertificate && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
                    isPropertyWebsite ? (int)PaymentType.PropertyWebsiteSSLCertificate : (int)PaymentType.AgentWebsiteSSLCertificate, idAppUser, idListing))
            {
                lineItems.Add(new SessionLineItemOptions //SSL Certificate
                {
                    Price = settings.StripeSSLCertificatePriceId,
                    Quantity = 1
                });
            }

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { CardPaymentMethodType },
                LineItems = lineItems,
                SuccessUrl = $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
                CancelUrl = $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
            };

            options.Mode = (!isUpdate || isUpgradePlan) ? StripeSessionModeSubscription : StripeSessionModePayment;

            var stripeSession = await sessionService.CreateAsync(options);

            // to add Annual or Monthly payment in Payments_Logs table,
            // if create property website Annual or Monthly
            // or if upgrade monthly to Annual
            if (!isUpdate || isUpgradePlan)
            {
                await ConfigurationBL.AddPaymentLogEntryAsync(idAppUser,
                    stripePayment.IdPaymentType, idListing, stripeSession.Id);
            }

            //To add customDomain payment in Payments_Logs table, if user chooses custom domain and it's not purchased yet.
            if (addCustomDomain &&
                !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
                    isPropertyWebsite ? (int)PaymentType.PropertyWebsiteCustomDomain : (int)PaymentType.AgentWebsiteCustomDomain, idAppUser, idListing))
            {
                await ConfigurationBL.AddPaymentLogEntryAsync(idAppUser,
                    isPropertyWebsite ? (int)PaymentType.PropertyWebsiteCustomDomain : (int)PaymentType.AgentWebsiteCustomDomain, idListing, stripeSession.Id);
            }

            //To add SSLCertificate payment in Payments_Logs table, if user chooses SSLCertificate and it's not purchased yet.
            if (addSSLCertificate &&
                !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
                    isPropertyWebsite ? (int)PaymentType.PropertyWebsiteSSLCertificate : (int)PaymentType.AgentWebsiteSSLCertificate, idAppUser, idListing))
            {
                await ConfigurationBL.AddPaymentLogEntryAsync(idAppUser,
                    isPropertyWebsite ? (int)PaymentType.PropertyWebsiteSSLCertificate : (int)PaymentType.AgentWebsiteSSLCertificate, idListing, stripeSession.Id);
            }

            return stripeSession;
        }

        private async Task<SubscriptionCreateResponse> CreateStripeSubscription(ApplicationUser currentUser,
            int? subscriptionPlanType, bool addCustomDomain, 
			bool addSSLCertificate, string idListing, string paymentBehavior)
        {
            var subscriptionCreateResponse = new SubscriptionCreateResponse();            
            var subscriptionItems = new List<SubscriptionItemOptions>();
            var displayItems = new Dictionary<string, long>();
            long total = 0;

            // if idListing is not IsNullOrWhiteSpace, it's a property website, else agent website
            var isPropertyWebsite = !string.IsNullOrWhiteSpace(idListing);           

			// if user chooses Monthly plan, it's true, else false.
			var isMonthlySub = subscriptionPlanType == (int)SubscriptionPlanType.Monthly;

			// if user chooses various interval(month and year) items it's true, else false.
            var isVariousIntervalItems = isMonthlySub && (addCustomDomain || addSSLCertificate);

            // Create or retrive a customer
            // If customerId exists for current user retrieve customer, else create a stripe customer for current user and save CustomerId in DB.
            var customer = await CreateOrRetrieveStripeCustomer(currentUser);

			// Automatically save the payment method to the subscription
			// when the first payment is successful.
			var paymentSettings = new SubscriptionPaymentSettingsOptions
			{
				SaveDefaultPaymentMethod = "on_subscription",
			};

            // Create monthly/annual propertywebsite/agentwebsite
            var stripePlanPayment = new StripePayment();
            if (subscriptionPlanType != null && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(isMonthlySub
                    ? isPropertyWebsite ? (int)PaymentType.MonthlyPropertyWebsite : (int)PaymentType.MonthlyAgentWebsite
                    : isPropertyWebsite ? (int)PaymentType.AnnualPropertyWebsite : (int)PaymentType.AnnualAgentWebsite,
					  currentUser.IdAppUser, idListing))
            {
                stripePlanPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(isMonthlySub
					? isPropertyWebsite ? PaymentType.MonthlyPropertyWebsite : PaymentType.MonthlyAgentWebsite
					: isPropertyWebsite ? PaymentType.AnnualPropertyWebsite : PaymentType.AnnualAgentWebsite);

				subscriptionItems.Add(new SubscriptionItemOptions
				{					
					Price = stripePlanPayment.StripePriceId,
				});

				displayItems.Add(stripePlanPayment.DisplayName, stripePlanPayment.Cost);
                total = total + stripePlanPayment.Cost;
            }

			// A custom domain add for purchase, if user chooses custom domain and it's not purchased yet.
			if (addCustomDomain && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
					isPropertyWebsite ? (int)PaymentType.PropertyWebsiteCustomDomain : (int)PaymentType.AgentWebsiteCustomDomain, currentUser.IdAppUser, idListing))
			{
                var customDomainPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                    isPropertyWebsite ? PaymentType.PropertyWebsiteCustomDomain : PaymentType.AgentWebsiteCustomDomain);

                if (!isVariousIntervalItems)
				{
					subscriptionItems.Add(new SubscriptionItemOptions
					{
						Price = customDomainPayment.StripePriceId,
					});
				}

                displayItems.Add(customDomainPayment.DisplayName, customDomainPayment.Cost);
                total = total + customDomainPayment.Cost;
            }

			// A SSLCertificate add for purchase, if user chooses SSLCertificate and it's not purchased yet.
			if (addSSLCertificate && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
					isPropertyWebsite ? (int)PaymentType.PropertyWebsiteSSLCertificate : (int)PaymentType.AgentWebsiteSSLCertificate, currentUser.IdAppUser, idListing))
			{
                var sslPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                    isPropertyWebsite ? PaymentType.PropertyWebsiteSSLCertificate : PaymentType.AgentWebsiteSSLCertificate);

                if (!isVariousIntervalItems)
				{
					
					subscriptionItems.Add(new SubscriptionItemOptions
					{
						Price = sslPayment.StripePriceId,
					});
				}

                displayItems.Add(sslPayment.DisplayName, sslPayment.Cost);
                total = total + sslPayment.Cost;
            }

			// Create the subscription. Note we're expanding the Subscription's
			// latest invoice and that invoice's payment_intent
			// so we can pass it to the front end to confirm the payment
			var subscriptionOptions = new SubscriptionCreateOptions
			{				
                Customer = customer.Id,
                Items = subscriptionItems,
				PaymentSettings = customer.InvoiceSettings.DefaultPaymentMethodId != null ? null : paymentSettings,
				PaymentBehavior = paymentBehavior,
			};
			//subscriptionOptions.AddExpand("latest_invoice");
			subscriptionOptions.AddExpand("latest_invoice.payment_intent");
            //subscriptionOptions.AddExpand("latest_invoice.payment_intent.invoice");
            var subscriptionService = new SubscriptionService();
			Subscription subscription = subscriptionService.Create(subscriptionOptions);

            // Create monthly/annual propertywebsite/agentwebsite            
            if (subscriptionPlanType != null && !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(isMonthlySub
                    ? isPropertyWebsite ? (int)PaymentType.MonthlyPropertyWebsite : (int)PaymentType.MonthlyAgentWebsite
                    : isPropertyWebsite ? (int)PaymentType.AnnualPropertyWebsite : (int)PaymentType.AnnualAgentWebsite,
                      currentUser.IdAppUser, idListing))
            {
				await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
                    stripePlanPayment.IdPaymentType, idListing, subscription.Id);
			}

			//To add customDomain payment in Payments_Logs table, if user chooses custom domain and it's not purchased yet.
			if (addCustomDomain && !isVariousIntervalItems &&
                !await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
					isPropertyWebsite ? (int)PaymentType.PropertyWebsiteCustomDomain : (int)PaymentType.AgentWebsiteCustomDomain, currentUser.IdAppUser, idListing))
			{
				await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
					isPropertyWebsite ? (int)PaymentType.PropertyWebsiteCustomDomain : (int)PaymentType.AgentWebsiteCustomDomain, idListing, subscription.Id);
			}

			//To add SSLCertificate payment in Payments_Logs table, if user chooses SSLCertificate and it's not purchased yet.
			if (addSSLCertificate && !isVariousIntervalItems &&
				!await ConfigurationBL.CheckPaymentAsPaidByPaymentTypeAsync(
					isPropertyWebsite ? (int)PaymentType.PropertyWebsiteSSLCertificate : (int)PaymentType.AgentWebsiteSSLCertificate, currentUser.IdAppUser, idListing))
			{
				await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
					isPropertyWebsite ? (int)PaymentType.PropertyWebsiteSSLCertificate : (int)PaymentType.AgentWebsiteSSLCertificate, idListing, subscription.Id);
			}            

			if(subscription.Status == "active")
			{
				await ConfigurationBL.UpdatePaymentLogEntryAsync(
								subscription.LatestInvoice?.PaymentIntent?.Invoice?.Id,
								subscription.LatestInvoice?.PaymentIntent?.Invoice?.Status,
								subscription.Id,
								"paid",
								subscription.LatestInvoice?.PaymentIntent?.PaymentMethodTypes?.FirstOrDefault(),
								subscription.CurrentPeriodEnd);
			}

            subscriptionCreateResponse.Subscription = subscription;
            subscriptionCreateResponse.DisplayItems = displayItems;
            subscriptionCreateResponse.Total = total;
			subscriptionCreateResponse.PaymentMethod = customer.InvoiceSettings.DefaultPaymentMethodId;

            return subscriptionCreateResponse;
        }

		private async Task<Customer> CreateOrRetrieveStripeCustomer(ApplicationUser currentUser)
		{            
            var customerId = currentUser.StripeCustomerId;
            var customerService = new CustomerService();
            var customer = new Customer();
            // If customerId exists for current user retrieve customer else create a stripe customer for current user and save CustomerId in DB.
            if (!string.IsNullOrWhiteSpace(customerId))
			{
                // Get customer from stripe.
                customer = customerService.Get(customerId);
            }
			else
			{
                var customerCreateOptions = new CustomerCreateOptions
                {
                    Email = currentUser.Email,
                    Name = currentUser.Name,
                    Metadata = new Dictionary<string, string>
                                {
                                    { "IdAppUser", currentUser.IdAppUser.ToString() },
                                },
                };
                // create customer on stripe.
                customer = customerService.Create(customerCreateOptions);
                // save customerId in DB.
                await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token, stripeCustomerId: customer.Id);
                DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
                DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;               
            }
            return customer;
        }
		private async Task UpdateCustomerDefaultPaymentMethod(ApplicationUser currentUser, string paymentMethod)
		{			           
			if (!string.IsNullOrWhiteSpace(paymentMethod))
			{
                var customerId = currentUser.StripeCustomerId;
                var customerService = new CustomerService();
				var options = new CustomerUpdateOptions
				{
					InvoiceSettings = new CustomerInvoiceSettingsOptions
					{
						DefaultPaymentMethod = paymentMethod,
					},
				};
				// Update customer default_payment_method on stripe
				customerService.Update(customerId, options);

				// Save user default_payment_method on DB
				await AccountBL.UpdateApplicationUserAsync(authenticationToken: currentUser.Token, stripeDefaultPaymentMethodId: paymentMethod);
                DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
				DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
				currentUser = AuthenticationManager.CurrentUser;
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

        private static string GetResponseMessage(string action, int IdPaymentType, bool isPropertyWebsite, string websiteUrl)
        {
            if (action != OrderSuccess)
            {
                return "<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>";
            }

            if (isPropertyWebsite)
            {
                return $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: {websiteUrl}</h1></body></html>";
            }

            switch (IdPaymentType)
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
        public class SubscriptionCreateResponse
        {           
            public Subscription Subscription { get; set; }
            
            public Dictionary<string, long> DisplayItems { get; set; }
            public long Total { get; set; }
            public string PaymentMethod { get; set; }
        }
    }
}
