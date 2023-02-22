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
        private const string CreateMonthlyPropertyWebsiteCheckoutSession = "CreateMonthlyPropertyWebsiteCheckoutSession";
        private const string CreateAnnuallyPropertyWebsiteCheckoutSession = "CreateAnnuallyPropertyWebsiteCheckoutSession";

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
                        var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                            PaymentType.PropertyWebsite);
                        var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
                            ? $"https://{hostUrl}/DashboardPage"
                            : $"https://{hostUrl}/ListingDetailPage/{idListing}";

                        var options = new SessionCreateOptions
                        {
                            PaymentMethodTypes = new List<string>
                        {
                            CardPaymentMethodType,
                        },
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
                                            : "Property Website",
                                    }
                                },
                                Quantity = 1,
                            },
                        },
                            Mode = StripeSessionModePayment,
                            SuccessUrl =
                                $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
                            CancelUrl =
                                $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}",
                        };

                        var service = new SessionService();
                        var session = await service.CreateAsync(options);

                        await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
                            idListing, session.Id);

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new
                            {
                                sessionId = session.Id,
                                stripeKey = stripePublishableApiKey
                            }
                        };
                    }

                case CreateAgentWebsiteCheckoutSession:
                    {
                        var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                            PaymentType.AgentWebsite);

                        var options = new SessionCreateOptions
                        {
                            PaymentMethodTypes = new List<string>
                        {
                            CardPaymentMethodType,
                        },
                            LineItems = new List<SessionLineItemOptions>
                        {
                            new SessionLineItemOptions
                            {
                                Price = settings.StripeSubscriptionAgentWebsitePriceId,
								// For metered billing, do not pass quantity
								Quantity = 1,
                            },
                        },
                            Mode = StripeSessionModeSubscription,
                            SuccessUrl =
                                $"https://{hostUrl}/DashboardPage?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
                            CancelUrl =
                                $"https://{hostUrl}/DashboardPage?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}",
                        };

                        var service = new SessionService();
                        var session = await service.CreateAsync(options);

                        await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
                            null, session.Id);

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new
                            {
                                sessionId = session.Id,
                                stripeKey = stripePublishableApiKey
                            }
                        };
                    }

                case CreateFullVelocityCheckoutSession:
                    {
                        var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                            PaymentType.FullVelocity);

                        var options = new SessionCreateOptions
                        {
                            PaymentMethodTypes = new List<string>
                        {
                            CardPaymentMethodType,
                        },
                            LineItems = new List<SessionLineItemOptions>
                        {
                            new SessionLineItemOptions
                            {
                                Price = settings.StripeSubscriptionFullVelocityPriceId,
								// For metered billing, do not pass quantity
								Quantity = 1,
                            },
                        },
                            Mode = StripeSessionModeSubscription,
                            SuccessUrl =
                                $"https://{hostUrl}/DashboardPage?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
                            CancelUrl =
                                $"https://{hostUrl}/DashboardPage?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}",
                        };

                        var service = new SessionService();
                        var session = await service.CreateAsync(options);

                        await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
                            null, session.Id);

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new
                            {
                                sessionId = session.Id,
                                stripeKey = stripePublishableApiKey
                            }
                        };
                    }

                case CreateMonthlyPropertyWebsiteCheckoutSession:
                    {
                        var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
                        var callbackPage = ActionParameters.GetString("callbackPage") ?? string.Empty;
                        var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                            PaymentType.MonthlyPropertyWebsite);
                        var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
                            ? $"https://{hostUrl}/DashboardPage"
                            : $"https://{hostUrl}/ListingDetailPage/{idListing}";

                        var options = new SessionCreateOptions
                        {
                            PaymentMethodTypes = new List<string>
                        {
                            CardPaymentMethodType,
                        },
                            LineItems = new List<SessionLineItemOptions>
                        {
                            new SessionLineItemOptions
                            {
                                Price = settings.StripeSubscriptionMonthlyPropertyWebsitePriceId,
								// For metered billing, do not pass quantity
								Quantity = 1,
                            },
                        },
                            Mode = StripeSessionModeSubscription,
                            SuccessUrl =
                                $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
                            CancelUrl =
                                $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}",
                        };

                        var service = new SessionService();
                        var session = await service.CreateAsync(options);

                        await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
                            idListing, session.Id);

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new
                            {
                                sessionId = session.Id,
                                stripeKey = stripePublishableApiKey
                            }
                        };
                    }

                case CreateAnnuallyPropertyWebsiteCheckoutSession:
                    {
                        var idListing = ActionParameters.GetString("idListing") ?? string.Empty;
                        var callbackPage = ActionParameters.GetString("callbackPage") ?? string.Empty;
                        var stripePayment = await ConfigurationBL.GetConfigurationPaymentTypeAsync(
                            PaymentType.AnnuallyPropertyWebsite);
                        var redirectURL = !string.IsNullOrEmpty(callbackPage) && callbackPage == ViewName.Dashboard
                            ? $"https://{hostUrl}/DashboardPage"
                            : $"https://{hostUrl}/ListingDetailPage/{idListing}";

                        var options = new SessionCreateOptions
                        {
                            PaymentMethodTypes = new List<string>
                            { 
                                CardPaymentMethodType,
                            },
                            LineItems = new List<SessionLineItemOptions>
                            {
                                new SessionLineItemOptions
                                {
                                    Price = settings.StripeSubscriptionAnnuallyPropertyWebsitePriceId,
								    // For metered billing, do not pass quantity
								    Quantity = 1,
                                },
                            },
                            Mode = StripeSessionModeSubscription,
                            SuccessUrl =
                                $"{redirectURL}?status=successful-payment&session_id={{CHECKOUT_SESSION_ID}}",
                            CancelUrl =
                                $"{redirectURL}?status=cancel-payment&session_id={{CHECKOUT_SESSION_ID}}",
                        };

                        var service = new SessionService();
                        var session = await service.CreateAsync(options);

                        await ConfigurationBL.AddPaymentLogEntryAsync(currentUser.IdAppUser, stripePayment.IdPaymentType,
                            idListing, session.Id);

                        return new ProcessActionResult
                        {
                            Status = true,
                            Data = new
                            {
                                sessionId = session.Id,
                                stripeKey = stripePublishableApiKey
                            }
                        };
                    }

                case OrderSuccess:
                case OrderCancel:
                    {
                        var sessionId = ActionParameters.GetString("session_id");

                        var sessionService = new SessionService();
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

                            // session.PaymentIntent.Status - is null for subscription
                            // session.PaymentIntent.Invoice.Id - is null for subscription
                            // session.PaymentIntent.Invoice.Status - is null for subscription
                            // we have stripeSession.SubscriptionId and stripeSession.PaymentMethodTypes?.FirstOrDefault()
                            await ConfigurationBL.UpdatePaymentLogEntryAsync(sessionId,
                                stripeSession.PaymentIntent?.Invoice?.Id,
                                stripeSession.PaymentIntent?.Invoice?.Status,
                                stripeSession.SubscriptionId,
                                stripeSession.PaymentStatus,
                                stripeSession.PaymentMethodTypes?.FirstOrDefault(),
                                subscriptionEndDate);

                            var websiteUrl = string.Empty; //"https://www.google.com/";
                            var isPropertyWebsite = !string.IsNullOrWhiteSpace(paymentLog.IdListing);
                            if (isPropertyWebsite)
                            {
                                var websiteData = await PropertyWebsiteBL.GetPropertyWebsiteAsync(paymentLog.IdListing);
                                websiteUrl = websiteData?.WebsiteUrl ?? string.Empty;
                            }

                            // if it is a successful subscription payment, the user role will be updated in DB (to FullVelocity or AgentWebsite)
                            // so we need to force update the user's profile data
                            if (isSubscription && action == OrderSuccess)
                            {
                                DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
                                // TODO: Add Force User Profile Reload and Test It
                                //DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;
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
                                Message = action == OrderSuccess
                                    ? (!isPropertyWebsite
                                        ? (paymentLog.IdPaymentType == 4
                                            ? "<html><body><h1>Thank you for purchasing Velocity CRM!</h1></body></html>"
                                            : "<html><body><h1>Thank you for purchasing Agent Website!</h1></body></html>"
                                        )
                                        : $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: {websiteUrl}</h1></body></html>"
                                    )
                                    : "<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>"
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
                                    message = "Subscription cancel error",
                                },
                                Message = $"Stripe subscription with id - {subscriptionId} - is not valid."
                            };
                        }

                        var service = new SubscriptionService();
                        var options = new SubscriptionUpdateOptions
                        {
                            CancelAtPeriodEnd = true
                        };

                        try
                        {
                            var subscription = await service.UpdateAsync(subscriptionId, options);

                            var records = await ConfigurationBL.CancelSubscriptionAsync(subscriptionId,
                                subscription.CurrentPeriodEnd);                           

                            // if it is a successful subscription cancellation, the user role will be updated in DB (to FreeAgent or AgentWebsite)
                            // so we need to force update the user's profile data                            
                                DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;                            
                            // TODO: Add Force User Profile Reload and Test It
                            //DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;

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
                                    message = "Subscription cancel error",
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
                                    message = "Subscription cancel error",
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

        private static async Task<DateTime?> GetSubscriptionEndDate(bool isSubscription, Session stripeSession)
        {
            if (!isSubscription || string.IsNullOrWhiteSpace(stripeSession.SubscriptionId))
            {
                return null;
            }

            var service = new SubscriptionService();
            var subscription = await service.GetAsync(stripeSession.SubscriptionId);

            return subscription?.CurrentPeriodEnd;
        }
    }
}
