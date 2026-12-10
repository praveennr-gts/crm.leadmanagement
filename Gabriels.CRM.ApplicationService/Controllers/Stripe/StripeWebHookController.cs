using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums.Stripe;
using Gabriels.CRM.BusinessLayer.EnvironmentVariables;
using Gabriels.CRM.BusinessLayer.StripePayments;
using Gabriels.CRM.Common.Constants;
using log4net;
using Stripe;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService.Controllers
{
    public class StripeWebHookController : ApiController
	{
		private const string StripeWebhookSigningSecretVariableName = "StripeWebhookSigningSecret";

		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		private readonly IStripePaymentsBL StripePaymentsBL;

		private readonly IEnvironmentVariablesBL _environmentVariablesBL;

		public StripeWebHookController(IStripePaymentsBL stripePaymentsBL, IEnvironmentVariablesBL environmentVariablesBL)
		{
            StripePaymentsBL = stripePaymentsBL;
			_environmentVariablesBL = environmentVariablesBL;
		}

        [HttpPost]
		public async Task<HttpResponseMessage> Index()
		{
			var json = await new StreamReader(HttpContext.Current.Request.InputStream).ReadToEndAsync();

			try
			{
				var secret = await _environmentVariablesBL.GetEnvironmentVariableAsync(StripeWebhookSigningSecretVariableName);
				if (string.IsNullOrWhiteSpace(secret))
				{
					Logger.Error("Stripe WebHook Error :: StripeWebhookSigningSecret is not configured");
					return Request.CreateResponse(HttpStatusCode.BadRequest, "bad request");
				}

				var signature = HttpContext.Current.Request.Headers["Stripe-Signature"];
				if (string.IsNullOrWhiteSpace(signature))
				{
					Logger.Error("Stripe WebHook Error :: Stripe-Signature header is missing");
					return Request.CreateResponse(HttpStatusCode.BadRequest, "bad request");
				}

				var stripeEvent = EventUtility.ConstructEvent(json, signature, secret,
					throwOnApiVersionMismatch: false);

				// Handle the event
				switch (stripeEvent.Type)
				{
                    case Events.CustomerSubscriptionUpdated:
					{
                        await HandleSubscriptionUpdated(stripeEvent);
                        break;
					}
                    case Events.CustomerSubscriptionDeleted:
					{
                        await HandleSubscriptionDeleted(stripeEvent);
                        break;
					}
                    case Events.ChargeFailed:
					{
						break;
					}
					case Events.InvoicePaymentFailed:
					{
						break;
					}
					case Events.PaymentIntentPaymentFailed:
					{
						break;
					}
					case Events.PaymentIntentSucceeded:
					{
						// var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
						// Then define and call a method to handle the successful payment intent.
						// handlePaymentIntentSucceeded(paymentIntent);
						break;
					}
					case Events.PaymentMethodAttached:
					{
						// var paymentMethod = stripeEvent.Data.Object as PaymentMethod;
						// Then define and call a method to handle the successful attachment of a PaymentMethod.
						// handlePaymentMethodAttached(paymentMethod);
						break;
					}
					// ... handle other event types
					default:
					{
						// Unexpected event type
						Logger.Info($"Stripe WebHook Error :: Unhandled event type: {stripeEvent.Type}");
						break;
						/* Logged so far:
						balance.available
						charge.succeeded
						checkout.session.completed
						checkout.session.expired
						customer.created
						customer.subscription.created
						customer.subscription.deleted
						customer.updated
						invoice.created
						invoice.finalized
						invoice.paid
						invoice.payment_succeeded
						invoice.upcoming
						invoice.updated
						payment_intent.canceled
						payment_intent.created
						payout.created
						payout.paid
						plan.created
						price.created
						product.updated
						reporting.report_type.updated
						*/
						}
				}

				return Request.CreateResponse(HttpStatusCode.OK, "everything ok");
			}
			catch (StripeException exception)
			{
				Logger.Error(
					$"Stripe WebHook Error :: Signature/Parsing Error :: {exception.Message} :: {Environment.NewLine}" +
					$"Exception :: HttpStatusCode :: {exception.HttpStatusCode} :: {Environment.NewLine}" +
					$"StripeError :: {exception.StripeError} :: ");
				return Request.CreateResponse(HttpStatusCode.BadRequest, "bad request");
			}
			catch (Exception exception)
			{
				Logger.Error(
					$"Stripe WebHook Error :: {Environment.NewLine}" +
					$"Message :: HttpStatusCode :: {exception.Message} :: {Environment.NewLine}" +
					$"Source :: {exception.Source} :: {Environment.NewLine}" +
					$"StackTrace :: {exception.StackTrace} :: ");
				return Request.CreateResponse(HttpStatusCode.BadRequest, "bad request");
			}
		}

        private async Task HandleSubscriptionUpdated(Event stripeEvent)
        {
            var subscription = GetSubscription(stripeEvent);
			if (subscription == null)
			{
				return;
			}

            var status = GetSubscriptionStatus(subscription);
			if (!status.HasValue)
			{
				return;
			}

            switch (status.Value)
            {               
                case StripeSubscriptionStatus.Unpaid:
				{ 
                    await StripePaymentsBL.HandleStripeSubscriptionCanceled(subscription);
					break;
				}

                case StripeSubscriptionStatus.Active:
				{ 
                    await StripePaymentsBL.UpdateSubscriptionEndDateAsync(
                        subscription.Id,
                        PaymentStatus.Paid,
                        subscription.CurrentPeriodEnd);
						break;
				}
            }
        }

        private async Task HandleSubscriptionDeleted(Event stripeEvent)
        {
            var subscription = GetSubscription(stripeEvent);
			if (subscription == null)
			{
				return;
			}

            var status = GetSubscriptionStatus(subscription);
			if (!status.HasValue)
			{
				return;
			}
            
            if (status.Value == StripeSubscriptionStatus.Canceled)
            {
                await StripePaymentsBL.UpdateSubscriptionEndDateAsync(
                    subscription.Id,
                    PaymentStatus.Canceled,
                    DateTime.Now);
            }
        }

        private Subscription GetSubscription(Event stripeEvent)
        {
            return stripeEvent?.Data?.Object as Subscription;
        }

        private StripeSubscriptionStatus? GetSubscriptionStatus(Subscription subscription)
        {
            return StripeSubscriptionStatusExtensions.Parse(subscription.Status);
        }
    }
}
