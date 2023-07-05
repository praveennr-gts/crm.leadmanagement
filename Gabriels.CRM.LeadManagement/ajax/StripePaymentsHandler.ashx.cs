using Gabriels.CRM.BusinessLayer.PropertyWebsite;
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
		private const string CreateMonthlyPropertyWebsiteCheckoutSession =
			"CreateMonthlyPropertyWebsiteCheckoutSession";
		private const string CreateAnnualPropertyWebsiteCheckoutSession =
			"CreateAnnualPropertyWebsiteCheckoutSession";
		private const string BuyCustomDomainCheckoutSession = "BuyCustomDomainCheckoutSession";
		private const string BuySSLcertificateCheckoutSession = "BuySSLcertificateCheckoutSession";

		//[HttpGet("/order/success")]
		private const string OrderSuccess = "OrderSuccess";
		private const string OrderCancel = "OrderCancel";
		private const string CancelSubscription = "CancelSubscription";

		private const string CardPaymentMethodType = "card";
		private const string USDCurrency = "usd";
		private const string StripeSessionModePayment = "payment";
		private const string StripeSessionModeSubscription = "subscription";

		public IPropertyWebsiteBL PropertyWebsiteBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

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
					var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
					var callbackPage = ActionParameters.GetString("callbackPage") ?? string.Empty;

					var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
						? $"https://{hostUrl}/DashboardPage"
						: $"https://{hostUrl}/ListingDetailPage/{idListing}";

					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.PropertyWebsite);

					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = new List<SessionLineItemOptions>
						{
							new SessionLineItemOptions
							{
								PriceData = new SessionLineItemPriceDataOptions
								{
									// the amount sent to Stripe is in cents, we set it in dollars
									// can we set it up in cents as well?
									UnitAmount = stripePayment.Cost * 100,
									Currency = USDCurrency,
									ProductData = new SessionLineItemPriceDataProductDataOptions
									{
										Name = !string.IsNullOrWhiteSpace(stripePayment.DisplayName)
											? stripePayment.DisplayName
											: "Property Website"
									}
								},
								Quantity = 1
							}
						},
						Mode = StripeSessionModePayment,
						SuccessUrl = $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl = $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

					var stripeSession = await sessionService.CreateAsync(options);
					await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
						idListing, stripeSession.Id);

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
							$"https://{hostUrl}/DashboardPage?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl =
							$"https://{hostUrl}/DashboardPage?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

					var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.AgentWebsite);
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

				case CreateMonthlyPropertyWebsiteCheckoutSession:
				{
					var domainType = ActionParameters.GetIntOrNull("domainType");
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
					var callbackPage = ActionParameters.GetString("callbackPage") ?? string.Empty;

					var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
						? $"https://{hostUrl}/DashboardPage"
						: $"https://{hostUrl}/ListingDetailPage/{idListing}";

					var propertyWebsitePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.MonthlyPropertyWebsite);

					var lineItems = new List<SessionLineItemOptions> //Monthly Property Website
					{
						new SessionLineItemOptions
						{
							PriceData = new SessionLineItemPriceDataOptions
							{
								UnitAmount = propertyWebsitePayment.Cost * 100,
								Currency = USDCurrency,
								ProductData = new SessionLineItemPriceDataProductDataOptions
								{
									Name = (!string.IsNullOrWhiteSpace(propertyWebsitePayment.DisplayName)
										? propertyWebsitePayment.DisplayName
										: "Monthly Property Website") + " " + idListing,
									Images = new List<string> { settings.StripeImageUrl }
								},
								Recurring = new SessionLineItemPriceDataRecurringOptions
								{
									Interval = "month", IntervalCount = 1
								}
							},
							Quantity = 1
						}
					};

					if (domainType == (int)DomainType.CustomDomain)
					{
						lineItems.Add(new SessionLineItemOptions //Custom Domain
						{
							Price = settings.StripeCustomDomainPriceId, Quantity = 1
						});
					}

					if (addSSLCertificate)
					{
						lineItems.Add(new SessionLineItemOptions //SSL Certificate
						{
							Price = settings.StripeSSLCertificatePriceId, Quantity = 1
						});
					}

					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = lineItems,
						Mode = StripeSessionModeSubscription,
						SubscriptionData = new SessionSubscriptionDataOptions { TrialPeriodDays = propertyWebsitePayment.TrialPeriodDays },
						SuccessUrl =
							$"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl =
							$"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

					var stripeSession = await sessionService.CreateAsync(options);
					await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
						propertyWebsitePayment.IdPaymentType, idListing, stripeSession.Id);

					if (domainType == (int)DomainType.CustomDomain)
					{
						var customDomainPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
							PaymentType.CustomDomain);
						await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
							customDomainPayment.IdPaymentType, idListing, stripeSession.Id);
					}

					if (addSSLCertificate)
					{
						var sslCertificatePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
							PaymentType.SSLCertificate);
						await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
							sslCertificatePayment.IdPaymentType, idListing, stripeSession.Id);
					}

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

				case CreateAnnualPropertyWebsiteCheckoutSession:
				{
					var domainType = ActionParameters.GetIntOrNull("domainType");
					var addSSLCertificate = ActionParameters.GetBoolOrNull("addSSLCertificate") ?? false;
					var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
					var callbackPage = ActionParameters.GetString("callbackPage") ?? string.Empty;

					var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
						? $"https://{hostUrl}/DashboardPage"
						: $"https://{hostUrl}/ListingDetailPage/{idListing}";

					var propertyWebsitePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
						PaymentType.AnnualPropertyWebsite);

					var lineItems = new List<SessionLineItemOptions> //Annual Property Website
					{
						new SessionLineItemOptions
						{
							PriceData = new SessionLineItemPriceDataOptions
							{
								UnitAmount = propertyWebsitePayment.Cost * 100,
								Currency = USDCurrency,
								ProductData = new SessionLineItemPriceDataProductDataOptions
								{
									Name = (!string.IsNullOrWhiteSpace(propertyWebsitePayment.DisplayName)
										? propertyWebsitePayment.DisplayName
										: "Annual Property Website") + " " + idListing,
									Images = new List<string> { settings.StripeImageUrl }
								},
								Recurring = new SessionLineItemPriceDataRecurringOptions
								{
									Interval = "year", IntervalCount = 1
								}
							},
							Quantity = 1
						}
					};

					if (domainType == (int)DomainType.CustomDomain)
					{
						lineItems.Add(new SessionLineItemOptions //Custom Domain
						{
							Price = settings.StripeCustomDomainPriceId, Quantity = 1
						});
					}

					if (addSSLCertificate)
					{
						lineItems.Add(new SessionLineItemOptions //SSL Certificate
						{
							Price = settings.StripeSSLCertificatePriceId, Quantity = 1
						});
					}

					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string> { CardPaymentMethodType },
						LineItems = lineItems,
						Mode = StripeSessionModeSubscription,
						SubscriptionData = new SessionSubscriptionDataOptions { TrialPeriodDays = propertyWebsitePayment.TrialPeriodDays },
						SuccessUrl =
							$"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
						CancelUrl =
							$"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}"
					};

					var stripeSession = await sessionService.CreateAsync(options);
					await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
						propertyWebsitePayment.IdPaymentType, idListing, stripeSession.Id);

					if (domainType == (int)DomainType.CustomDomain)
					{
						var customDomainPayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
							PaymentType.CustomDomain);
						await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
							customDomainPayment.IdPaymentType, idListing, stripeSession.Id);
					}

					if (addSSLCertificate)
					{
						var sslCertificatePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
							PaymentType.SSLCertificate);
						await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser,
							sslCertificatePayment.IdPaymentType, idListing, stripeSession.Id);
					}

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
						PaymentType.CustomDomain);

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
						PaymentType.SSLCertificate);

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

						if (paymentLog.IdPaymentType == (int)PaymentType.AnnualPropertyWebsite)
						{
							subscriptionEndDate = await EndSubscriptionAfterOneYear(isSubscription, stripeSession);
						}

						await ConfigurationBL.UpdatePaymentLogEntryAsync(sessionId,
							stripeSession.PaymentIntent?.Invoice?.Id,
							stripeSession.PaymentIntent?.Invoice?.Status,
							stripeSession.SubscriptionId,
							stripeSession.PaymentStatus,
							stripeSession.PaymentMethodTypes?.FirstOrDefault(),
							subscriptionEndDate);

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
					var subscriptionCancelOption = new SubscriptionUpdateOptions { CancelAtPeriodEnd = true };

					try
					{
						var subscription =
							await subscriptionService.UpdateAsync(subscriptionId, subscriptionCancelOption);

						var records = await ConfigurationBL.CancelSubscriptionAsync(subscriptionId,
							subscription.CurrentPeriodEnd);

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
						ExceptionLogger.LogException(
							new CRMException($"Exception thrown while canceling subscription - {subscriptionId}.",
								exception));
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

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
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

			switch(IdPaymentType)
			{
				case (int)PaymentType.FullVelocity:
					return "<html><body><h1>Thank you for purchasing Velocity CRM!</h1></body></html>";
				case (int)PaymentType.CustomDomain:
					return "<html><body><h1>Thank you for purchasing Custom Domain!</h1></body></html>";
				case (int)PaymentType.SSLCertificate:
					return "<html><body><h1>Thank you for purchasing SSL Certificate!</h1></body></html>";
				default:
					return "<html><body><h1>Thank you for purchasing Agent Website!</h1></body></html>";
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

		private static async Task<DateTime?> EndSubscriptionAfterOneYear(bool isSubscription, Session stripeSession)
		{
			if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
			{
				return null;
			}

			var subscriptionService = new SubscriptionService();
			var subscription = await subscriptionService.GetAsync(stripeSession.SubscriptionId);

			var subscriptionCancelOption = new SubscriptionUpdateOptions
			{
				CancelAt = subscription?.CurrentPeriodEnd.AddYears(1)
			};

			subscription = await subscriptionService.UpdateAsync(stripeSession.SubscriptionId,
				subscriptionCancelOption);
			return subscription?.CurrentPeriodEnd;
		}
	}
}
