using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Enums.Stripe;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Gabriels.CRM.BusinessLayer.PropertyWebsite;
using Gabriels.CRM.BusinessLayer.StripePayments;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using LeadManagement.ajax;
using LeadManagement.Utilities;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Configuration;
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
        private const string CreateBrokerWebsiteSubscription = "CreateBrokerWebsiteSubscription";
        private const string PaymentIntentStatusUpdate = "PaymentIntentStatusUpdate";
		private const string CreateSetupIntent = "CreateSetupIntent";
		private const string SaveUserDefaultPaymentMethod = "SaveUserDefaultPaymentMethod";

		//[HttpGet("/order/success")]
		private const string OrderSuccess = "OrderSuccess";
		private const string OrderCancel = "OrderCancel";
		private const string CancelSubscription = "CancelSubscription";

		public const string StripeSecretApiKeyAgentWebsiteVariableName = "StripeSecretApiKeyPropertyWebsite";
		public const string StripeSecretApiKeyPropertyWebsiteVariableName = "StripeSecretApiKeyPropertyWebsite";

        private const string CheckPromoCodeAvailability = "CheckPromocodeAvailability";

        private const string ActivateAgentWebsiteSubscription = "ActivateAgentWebsiteSubscription";
        private const string DeactivateAgentWebsiteSubscription = "DeactivateAgentWebsiteSubscription";
        private const string CheckPaymentMethodAvailability = "CheckPaymentMethodAvailability";

		private const string GetAllActiveSubscriptions = "GetAllActiveSubscriptions";

        private const string GetCustomerCardInfo = "GetCustomerCardInfo";

        private const string ProductCheckout = "ProductCheckout";

        public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		public IEnvironmentVariablesBL EnvironmentVariablesBL { get; set; }

        public IStripePaymentsBL StripePaymentsBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var settings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();
			var sessionService = new SessionService();

			var currentUser = AuthenticationManager.CurrentUser;
			var hostUrl = string.IsNullOrWhiteSpace(HttpContext.Current.Request.Url.Host) ? currentUser.Website.VelocityWebsiteUrl : HttpContext.Current.Request.Url.Host;

            var bwsWebStart = Convert.ToInt32(ConfigurationManager.AppSettings["BWSwebsiteIdStartsFrom"]);
            var isBroker = currentUser.CurrentContext.IdAccountGroup >= bwsWebStart;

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
					var stripePayment = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(PaymentType.FullVelocity);
					var stripeSession = await sessionService.CreateAsync(options);
					await StripePaymentsBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType, null, stripeSession.Id, null, stripePayment.StripePriceId);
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
						var paymentLog = await StripePaymentsBL.GetPaymentLogEntryAsync(sessionId);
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
						var subscriptionEndDate = await StripePaymentsBL.GetStripeSubscriptionEndDate(isSubscription, stripeSession);
						await StripePaymentsBL.UpdatePaymentLogEntryAsync(
							stripeSession.PaymentIntent?.Invoice?.Id,
							stripeSession.PaymentIntent?.Invoice?.Status,
							stripeSession.SubscriptionId,
							stripeSession.PaymentStatus,
							stripeSession.PaymentMethodTypes?.FirstOrDefault(),
							subscriptionEndDate, null, null);

						// get monthly plan subscription Id for cancel after successful payment
						// if listing has paid both monthly and annual plan return the monthly subscription Id
						// or otherwise return null
						var monthlyPlanSubscriptionId = action == OrderSuccess ? await StripePaymentsBL.GetMonthlyPlanSubscriptionIdForCancelAsync(paymentLog.IdAppUser, paymentLog.IdListing, paymentLog.IdAgent) : string.Empty;

						// cancel the monthly subscription immediately, after successful payment both stripe and DB,
						// if listing has paid status both monthly and annual plan  
						if (action == OrderSuccess && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
						{
							var subscriptionService = new SubscriptionService();
							await subscriptionService.CancelAsync(monthlyPlanSubscriptionId);
							await StripePaymentsBL.CancelSubscriptionAsync(monthlyPlanSubscriptionId, DateTime.Now, paymentLog.IdListing, paymentLog.IdAgent);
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
							Message = StripePaymentsBL.GetResponseMessage(action, paymentLog.IdPaymentType, isPropertyWebsite, websiteUrl)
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
					var subscriptionId = ActionParameters.GetString("SubscriptionId") ?? string.Empty;
					var idListing = ActionParameters.GetString("idListing");
					var idAgent = ActionParameters.GetString("idAgent");
					if (string.IsNullOrWhiteSpace(subscriptionId) && FeatureConfiguration.IsFeatureEnabled(FeatureFlags.EnablePropertyWebsiteWithoutStripe))
					{
						var response = await StripePaymentsBL.CancelPropertyWebsiteWithoutStripeAsync(idListing);
						return new ProcessActionResult
						{
							Status = response, 
							Message = response ? "Inactive property website successfully." : "Failed to inactive property website."
                        };
					}

					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);					
					var singleInvoiceSubscriptionId = await StripePaymentsBL.GetSingleInvoiceSubscriptionIdAsync(currentUser.IdAppUser);
                    var isSingleInvoiceSubscription = !string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId);
                    if (string.IsNullOrWhiteSpace(subscriptionId))
					{
						return new ProcessActionResult
						{
							Status = false, Message = "No Subscription ID provided."
						};
					}

					var paymentLogs = await StripePaymentsBL.GetSubscriptionByIdAsync(subscriptionId);
					var paymentLog = paymentLogs.FirstOrDefault(x => x.SubscriptionId == subscriptionId && (x.IdListing == idListing || x.IdAgent == idAgent) && x.PaymentStatus == PaymentStatus.Paid);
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

						if (isSingleInvoiceSubscription)
						{
							var paymentType = !string.IsNullOrWhiteSpace(idListing) ? PaymentType.MonthlyPropertyWebsite 
									: PaymentType.MonthlyBrokerAgentWebsite;
                            var subscription = await subscriptionService.GetAsync(singleInvoiceSubscriptionId);
							var monthlyPlan = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(paymentType);
							var subscriptionItems = new List<SubscriptionItemOptions>();
							var options = new SubscriptionUpdateOptions();
							if (subscription.Items.Any(x => x.Price.Id == monthlyPlan.StripePriceId))
							{
								var subscriptionItem = subscription.Items.FirstOrDefault(x => x.Price.Id == monthlyPlan.StripePriceId);
								if (subscriptionItem != null && subscriptionItem.Quantity > 0)
								{
									subscriptionItems.Add(new SubscriptionItemOptions { Id = subscriptionItem.Id, Quantity = subscriptionItem.Quantity - 1 });
									options.Items = subscriptionItems;
									options.ProrationBehavior = "none";
									var service = new SubscriptionService();
									await service.UpdateAsync(subscription.Id, options);
									records = await StripePaymentsBL.CancelSubscriptionAsync(subscription.Id, DateTime.Now, idListing, idAgent);
								}								
							}
						}

						// cancel the subscription immediately, if monthly or annual property website,
						// otherwise cancel the subscription when current period end.
						if (paymentLog.IdPaymentType == (int)PaymentType.MonthlyPropertyWebsite 
								|| paymentLog.IdPaymentType == (int)PaymentType.AnnualPropertyWebsite
                                || paymentLog.IdPaymentType == (int)PaymentType.MonthlyBrokerAgentWebsite
                                || paymentLog.IdPaymentType == (int)PaymentType.AnnualBrokerAgentWebsite)
						{
							var multipleSubscriptions = await StripePaymentsBL.GetMultipleSubscriptionsForCancelByIdAsync(subscriptionId, idListing, isSingleInvoiceSubscription, idAgent);
							foreach (var subscription in multipleSubscriptions)
							{
								await subscriptionService.CancelAsync(subscription.SubscriptionId);
								records = await StripePaymentsBL.CancelSubscriptionAsync(subscription.SubscriptionId, DateTime.Now, idListing, idAgent);
							}
						}
						else
						{
							var subscriptionCancelOption = new SubscriptionUpdateOptions { CancelAtPeriodEnd = true };
							var subscription = await subscriptionService.UpdateAsync(subscriptionId, subscriptionCancelOption);
							records = await StripePaymentsBL.CancelSubscriptionAsync(subscriptionId, subscription.CurrentPeriodEnd, idListing, idAgent);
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
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var promoCode = ActionParameters.GetString("promocode");
					var idAgent = ActionParameters.GetString("idAgent");

					try
					{
						var subscriptionCreateResponse = await StripePaymentsBL.CreateStripeSubscription(currentUser, subscriptionPlanType, false, addSSLCertificate, null, "default_incomplete", promoCode, ProductType.AgentWebsite, idAgent);
						if(subscriptionCreateResponse.Status)
						{
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyAgentWebsite,
									subscriptionId = subscriptionCreateResponse.Subscription.Id,
									paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice?.PaymentIntent?.ClientSecret,
									setupItentClientSecret = subscriptionCreateResponse.Subscription.PendingSetupIntent?.ClientSecret,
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

				case CreateBrokerWebsiteSubscription:
				{
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyAgentWebsiteVariableName);
					var promoCode = ActionParameters.GetString("promocode");

					try
					{
						var subscriptionCreateResponse = await StripePaymentsBL.CreateBrokerWebsiteSubscription(currentUser);
						if(subscriptionCreateResponse.Status)
						{
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyAgentWebsite,
									subscriptionId = subscriptionCreateResponse.Subscription.Id,
									paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice?.PaymentIntent?.ClientSecret,
									setupItentClientSecret = subscriptionCreateResponse.Subscription.PendingSetupIntent?.ClientSecret,
									paymentMethod = subscriptionCreateResponse.PaymentMethod,
                                    isSingleInvoiceSubscription = subscriptionCreateResponse.IsSingleInvoiceSubscription,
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
					var promoCode = ActionParameters.GetString("promocode");

					try
					{
						var subscriptionCreateResponse = await StripePaymentsBL.CreatePropertyWebsiteSubscription(currentUser, subscriptionPlanType, addCustomDomain, addSSLCertificate, idListing, promoCode);
						if(subscriptionCreateResponse.Status)
						{
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyPropertyWebsite,
									subscriptionId = subscriptionCreateResponse.Subscription.Id,
									paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice?.PaymentIntent?.ClientSecret,
									setupItentClientSecret = subscriptionCreateResponse.Subscription.PendingSetupIntent?.ClientSecret,
									paymentMethod = subscriptionCreateResponse.PaymentMethod,
                                    isSingleInvoiceSubscription = subscriptionCreateResponse.IsSingleInvoiceSubscription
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
					var customer = await StripePaymentsBL.CreateOrRetrieveStripeCustomer(currentUser);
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
						await StripePaymentsBL.UpdateStripeCustomerDefaultPaymentMethod(currentUser, paymentMethod);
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
					var idAgent = ActionParameters.GetStringOrNull("idAgent");
					var idListing = ActionParameters.GetStringOrNull("idListing");
					bool isPropertyWebsite = !string.IsNullOrWhiteSpace(idListing);
                    bool isAgentWebsite = !string.IsNullOrWhiteSpace(idAgent);
					bool isBrokerWebsite = string.IsNullOrWhiteSpace(idListing) && string.IsNullOrWhiteSpace(idAgent);
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");					

					try
					{
						var subscriptionService = new SubscriptionService();
						var subscription = await subscriptionService.GetAsync(subscriptionId);

						var paymentLogs = await StripePaymentsBL.GetSubscriptionByIdAsync(subscriptionId);
						var paymentLog = paymentLogs.FirstOrDefault(x => x.SubscriptionId == subscriptionId);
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
						//// single invoice
						var singleInvoiceSubscriptionId = await StripePaymentsBL.GetSingleInvoiceSubscriptionIdAsync(currentUser.IdAppUser);
						if (!string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId))
						{
							var subscriptionItems = new List<SubscriptionItemOptions>();
							var options = new SubscriptionUpdateOptions();
						
							if(isBrokerWebsite)
							{                        
							
								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyBrokerWebsite, currentUser.IdAppUser, null, null))
								{	
									var brokerWebsitePayment = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(PaymentType.MonthlyBrokerWebsite);
									subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerWebsitePayment.StripePriceId });	
									await StripePaymentsBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)PaymentType.MonthlyBrokerWebsite, null, subscription.Id, null, brokerWebsitePayment.StripePriceId);
								}
								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.BrokerWebsiteAgent, currentUser.IdAppUser, null, null))
								{
									var brokerWebsiteAgentPayment = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(PaymentType.BrokerWebsiteAgent);                
									subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerWebsiteAgentPayment.StripePriceId });
									await StripePaymentsBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)PaymentType.BrokerWebsiteAgent, null, subscription.Id, null, brokerWebsiteAgentPayment.StripePriceId);
								}
								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.BrokerWebsiteMLS, currentUser.IdAppUser, null, null))
								{
									var brokerWebsiteMlsPayment = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(PaymentType.BrokerWebsiteMLS);							
									subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerWebsiteMlsPayment.StripePriceId });
									await StripePaymentsBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)PaymentType.BrokerWebsiteMLS, null, subscription.Id, null, brokerWebsiteMlsPayment.StripePriceId);
								}	
							}

							if(isAgentWebsite && subscriptionPlanType == (int)SubscriptionPlanType.Monthly)
							{
								var brokerAgentWebsitePayment = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(PaymentType.MonthlyBrokerAgentWebsite);
								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyBrokerAgentWebsite, currentUser.IdAppUser, null, idAgent))
								{							
									if (subscription.Items.Any(x => x.Price.Id == brokerAgentWebsitePayment.StripePriceId))
									{
										var subscriptionItem = subscription.Items.FirstOrDefault(x => x.Price.Id == brokerAgentWebsitePayment.StripePriceId);
										if (subscriptionItem != null)
										{
											subscriptionItems.Add(new SubscriptionItemOptions { Id = subscriptionItem.Id, Quantity = subscriptionItem.Quantity + 1 });
										}
									}
									else
									{
										subscriptionItems.Add(new SubscriptionItemOptions { Price = brokerAgentWebsitePayment.StripePriceId });
									}
								}						

								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyBrokerAgentWebsite, currentUser.IdAppUser, null, idAgent))
								{
									await StripePaymentsBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)PaymentType.MonthlyBrokerAgentWebsite, null, subscription.Id, idAgent, brokerAgentWebsitePayment.StripePriceId);
								}
							}
						
							if(isPropertyWebsite && subscriptionPlanType == (int)SubscriptionPlanType.Monthly)
							{
								var propertyWebsitePayment = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(PaymentType.MonthlyPropertyWebsite);
								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyPropertyWebsite, currentUser.IdAppUser, idListing, null))
								{							
									if (subscription.Items.Any(x => x.Price.Id == propertyWebsitePayment.StripePriceId))
									{
										var subscriptionItem = subscription.Items.FirstOrDefault(x => x.Price.Id == propertyWebsitePayment.StripePriceId);
										if (subscriptionItem != null)
										{
											subscriptionItems.Add(new SubscriptionItemOptions { Id = subscriptionItem.Id, Quantity = subscriptionItem.Quantity + 1 });
										}
									}
									else
									{
										subscriptionItems.Add(new SubscriptionItemOptions { Price = propertyWebsitePayment.StripePriceId });
									}
								}						

								if (!await StripePaymentsBL.CheckPaymentAsPaidByPaymentTypeAsync((int)PaymentType.MonthlyPropertyWebsite, currentUser.IdAppUser, idListing, null))
								{
									await StripePaymentsBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, (int)PaymentType.MonthlyPropertyWebsite, idListing, subscription.Id, null, propertyWebsitePayment.StripePriceId);
								}	
							}
							if(subscriptionItems.Count > 0) 
							{ 
								options.Items = subscriptionItems;
								options.ProrationBehavior = "always_invoice";
								var service = new SubscriptionService();
								subscription = await service.UpdateAsync(subscription.Id, options);
							}
						}
                            /////end single invoice
                            var subscriptionStatus = StripeSubscriptionStatusExtensions.Parse(subscription.Status);

                            await StripePaymentsBL.UpdatePaymentLogEntryAsync(
								subscription.LatestInvoice?.PaymentIntent?.Invoice?.Id,
								subscription.LatestInvoice?.PaymentIntent?.Invoice?.Status,
								subscription.Id,
                                subscriptionStatus.Value == StripeSubscriptionStatus.Active ? "paid" : subscription.Status,
								subscription.LatestInvoice?.PaymentIntent?.PaymentMethodTypes?.FirstOrDefault(),
								subscription.CurrentPeriodEnd, idAgent, idListing);

							var websiteUrl = string.Empty;
							
							if (isPropertyWebsite)
							{
								var websiteData = await PropertyWebsiteBL.GetPropertyWebsiteAsync(idListing);
								websiteUrl = websiteData?.WebsiteUrl ?? string.Empty;
							}

							// if it is a successful subscription payment
							// 1. we need to save default payment method in DB
							// 2. the user role will be updated in DB (to AgentWebsite), so we need to force update the user's profile data
							if (subscriptionStatus.Value == StripeSubscriptionStatus.Active)
							{
								await StripePaymentsBL.UpdateStripeCustomerDefaultPaymentMethod(currentUser, subscription.DefaultPaymentMethodId);
							}

							// get monthly plan subscription Id for cancel after successful payment
							// if subscription has paid both monthly and annual plan return the monthly subscription Id
							// or otherwise return null
							var monthlyPlanSubscriptionId = subscriptionStatus.Value == StripeSubscriptionStatus.Active ? await StripePaymentsBL.GetMonthlyPlanSubscriptionIdForCancelAsync(currentUser.IdAppUser, idListing, idAgent) : string.Empty;

							// cancel the monthly subscription immediately, after successful payment both stripe and DB,
							// if subscription has paid status both monthly and annual plan  
							if (string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId) && subscriptionStatus.Value == StripeSubscriptionStatus.Active && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
							{
								await subscriptionService.CancelAsync(monthlyPlanSubscriptionId);
								await StripePaymentsBL.CancelSubscriptionAsync(monthlyPlanSubscriptionId, DateTime.Now, idListing, idAgent);
							}

                            if (!string.IsNullOrWhiteSpace(singleInvoiceSubscriptionId) && subscriptionStatus.Value == StripeSubscriptionStatus.Active && !string.IsNullOrWhiteSpace(monthlyPlanSubscriptionId))
                            {
                                var monthlySubscription = await subscriptionService.GetAsync(monthlyPlanSubscriptionId);
								var payType = isPropertyWebsite ? PaymentType.MonthlyPropertyWebsite : PaymentType.MonthlyBrokerAgentWebsite;
                                var paymentTypeConfig = await StripePaymentsBL.GetConfigurationPaymentTypeAsync(payType);
                                var subscriptionItems = new List<SubscriptionItemOptions>();
                                var options = new SubscriptionUpdateOptions();
                                if (monthlySubscription.Items.Any(x => x.Price.Id == paymentTypeConfig.StripePriceId))
                                {
                                    var subscriptionItem = monthlySubscription.Items.FirstOrDefault(x => x.Price.Id == paymentTypeConfig.StripePriceId);
                                    if (subscriptionItem != null)
                                    {
                                        subscriptionItems.Add(new SubscriptionItemOptions { Id = subscriptionItem.Id, Quantity = subscriptionItem.Quantity - 1 });
                                    }

                                    options.Items = subscriptionItems;
                                    options.ProrationBehavior = "none";
                                    var service = new SubscriptionService();
                                    await service.UpdateAsync(monthlySubscription.Id, options);
                                    await StripePaymentsBL.CancelSubscriptionAsync(monthlySubscription.Id, DateTime.Now, idListing, idAgent);
                                }
                            }

                            // if various interval(month and year) items chosen, this CreateStripeSubscription method
                            // call again based on FE given input params,
                            // domainType is custom domain or addSSLCertificate is true.
                            if (addCustomDomain || addSSLCertificate)
							{                                
                                await StripePaymentsBL.CreateStripeSubscription(currentUser, null, addCustomDomain, addSSLCertificate, idListing, null, null,
                                    isPropertyWebsite ? ProductType.PropertyWebsite : isBroker && isAgentWebsite 
									? ProductType.BrokerAgentWebsite : ProductType.AgentWebsite, idAgent);
							}

							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									id = subscriptionId,
									modalTitle = subscriptionStatus.Value == StripeSubscriptionStatus.Active ? "Payment successful" : "Payment error",
									buttonText = subscriptionStatus.Value == StripeSubscriptionStatus.Active ? (!isPropertyWebsite ? "Close" : "View Website") : "Retry",
									link = websiteUrl,
									subscription = true,
									idPaymentType = paymentLog.IdPaymentType
								},
								Message = StripePaymentsBL.GetResponseMessage(action, paymentLog.IdPaymentType, isPropertyWebsite, websiteUrl)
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

				case CheckPromoCodeAvailability:
                {
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
					StripeSecretApiKeyPropertyWebsiteVariableName);
					try
					{
						return new ProcessActionResult
						{
							Status = await StripePaymentsBL.CheckAndGetPromoCode(currentUser, ActionParameters.GetString("promocode")) != null,
                        };
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to check promo code availability.", exception));
						return new ProcessActionResult
						{
							Status = false
						};
					}                        
                }

				case ActivateAgentWebsiteSubscription:
                {
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
                    StripeSecretApiKeyAgentWebsiteVariableName);
					var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");
					var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var idAgent = ActionParameters.GetString("idAgent") ?? string.Empty;
					var promoCode = ActionParameters.GetString("promocode");

					try
					{
						var subscriptionCreateResponse = await StripePaymentsBL.ActivateAgentWebsiteSubscription(currentUser, idAgent, subscriptionPlanType,
							addCustomDomain, addSSLCertificate, promoCode);
						if(subscriptionCreateResponse.Status)
						{
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyPropertyWebsite,
									subscriptionId = subscriptionCreateResponse.Subscription.Id,
									paymentIntentClientSecret = subscriptionCreateResponse.Subscription.LatestInvoice?.PaymentIntent?.ClientSecret,
									setupItentClientSecret = subscriptionCreateResponse.Subscription.PendingSetupIntent?.ClientSecret,
									paymentMethod = subscriptionCreateResponse.PaymentMethod,
                                    isSingleInvoiceSubscription = subscriptionCreateResponse.IsSingleInvoiceSubscription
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
						ExceptionLogger.LogException(new CRMException("Failed to activate agent website subscription.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed to activate agent website subscription."
                        };
					}                        
                }

				case DeactivateAgentWebsiteSubscription:
                {
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
                    StripeSecretApiKeyAgentWebsiteVariableName);
					try
					{
						return new ProcessActionResult
						{
							Status = await StripePaymentsBL.DeactivateAgentWebsiteSubscription(currentUser, ActionParameters.GetString("idAgent"))
                        };
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed deactivate agentWebsite subscription.", exception));
						return new ProcessActionResult
						{
							Status = false
						};
					}                        
                }

				case CheckPaymentMethodAvailability:
                {
					StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
					StripeSecretApiKeyPropertyWebsiteVariableName);
					try
					{
						return new ProcessActionResult
						{
							Status = await StripePaymentsBL.GetStripeCustomerPaymentMethod(currentUser) != null,
                        };
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to check payment method availability.", exception));
						return new ProcessActionResult
						{
							Status = false
						};
					}                        
                }

				case GetAllActiveSubscriptions:
				{
					try
					{
						var allActiveSubscriptions = (await StripePaymentsBL.GetAllActiveSubscriptionsAsync(
							currentUser.IdAppUser)).ToList();
						var totalCountByProductType = allActiveSubscriptions
							.GroupBy(subscription => subscription.ProductType)
							.Select(grouping => new
							{
								ProductType = grouping.Key,
								TotalCount = grouping.Count()
							}).ToList();

						return new ProcessActionResult
						{
							Status = true,
							Data = new
							{
								Subscriptions = allActiveSubscriptions,
								TotalCountByProductType = totalCountByProductType
							}
						};
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to get all active subscriptions.",
							exception));
						return new ProcessActionResult
						{
							Status = false
						};
					}
				}

				case GetCustomerCardInfo:
				{					
					try
					{
						StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);
						var paymentMethod = await StripePaymentsBL.GetCustomerDefaultPaymentMethod(currentUser);
                        return new ProcessActionResult
						{
							Status = paymentMethod?.Card?.Last4 != null,
							Data = new
							{
								last4 = paymentMethod?.Card?.Last4,
								brand = paymentMethod?.Card?.Brand
							},
                            Message = paymentMethod?.Card?.Last4 == null ? "Card not saved." : ""
                        };
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed to get card info.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed to get card info."
						};
					}
				}

				case ProductCheckout:
				{					
					try
					{
						StripeConfiguration.ApiKey = await EnvironmentVariablesBL.GetEnvironmentVariableAsync(
						StripeSecretApiKeyPropertyWebsiteVariableName);

						var subscriptionPlanType = ActionParameters.GetIntOrNull("subscriptionPlanType");
						var productType = ActionParameters.GetInt("productType");
						var addCustomDomain = ActionParameters.GetIntOrNull("domainType") == (int)DomainType.CustomDomain;
						var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
						var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
						var idAgent = ActionParameters.GetString("idAgent") ?? string.Empty;

						if (productType <= 0)
						{
							return new ProcessActionResult
							{
								Status = false, 
								Message = "Product type is required."
                            };
						}

						var customer = await StripePaymentsBL.CreateOrRetrieveStripeCustomer(currentUser);

						var checkoutItems = await StripePaymentsBL.GetCheckoutItems(currentUser, productType, 
							subscriptionPlanType, addCustomDomain, addSSLCertificate, idListing, idAgent);

                        if (string.IsNullOrWhiteSpace(customer.InvoiceSettings?.DefaultPaymentMethodId))
						{
							var options = new SetupIntentCreateOptions
							{
								Customer = customer.Id,
								AutomaticPaymentMethods = new SetupIntentAutomaticPaymentMethodsOptions
								{
									Enabled = true
								}
							};
							var service = new SetupIntentService();
							var setupIntent = await service.CreateAsync(options);
							return new ProcessActionResult
							{
								Status = true, Data = new
								{
									stripeKey = settings.StripePublishableApiKeyPropertyWebsite,
									setupItentClientSecret = setupIntent.ClientSecret,
                                    displayItems = checkoutItems.Item1.ToArray(),
                                    total = checkoutItems.Item2
                                }
							};
						}
                        
						return new ProcessActionResult
						{
							Status = true, Data = new
							{                                
                                displayItems = checkoutItems.Item1.ToArray(),
								total = checkoutItems.Item2
                            }
						};
					}
					catch (StripeException exception)
					{
						ExceptionLogger.LogException(new CRMException("Failed product checkout.", exception));
						return new ProcessActionResult
						{
							Status = false, Message = "Failed product checkout."
                        };
					}
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
    }
}
