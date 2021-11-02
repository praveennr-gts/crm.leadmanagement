using System;
using System.IO;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using log4net;
using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace Gabriels.CRM.ApplicationService.Controllers.Stripe
{
	[System.Web.Mvc.Route("api/[controller]")]
	public class StripeWebHookController : Controller
	{
		// This is your Stripe CLI web-hook secret for testing your endpoint locally.
		const string EndpointSecret = "whsec_T7Eeszje3dCcAAhYcmT0kDLqiXubtclZ";

		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		public IConfigurationBL ConfigurationBL { get; set; }

		[System.Web.Mvc.HttpPost]
		public async Task<IActionResult> Index()
		{
			var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

			try
			{
				//var stripeEvent = EventUtility.ParseEvent(json);
				var stripeEvent = EventUtility.ConstructEvent(json, Request.Headers["Stripe-Signature"], EndpointSecret);

				// Handle the event
				switch (stripeEvent.Type)
				{
					case Events.CustomerSubscriptionUpdated:
					{
						var stripeSubscription = (Subscription) stripeEvent.Data.Object;
						// Then define and call a method to handle the subscription update status.
						if (stripeSubscription != null && (stripeSubscription.Status == "canceled" ||
						                                   stripeSubscription.Status == "unpaid"))
						{
							await HandleStripeSubscriptionCanceled(stripeSubscription);
						}

						break;
					}
					case Events.PaymentIntentPaymentFailed:
					{
						break;
					}
					case Events.InvoicePaymentFailed:
					{
						break;
					}
					case Events.ChargeFailed:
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
						Logger.Error($"Stripe WebHook Error :: Unhandled event type: {stripeEvent.Type}");
						break;
					}
				}

				return Ok();
			}
			catch (StripeException exception)
			{
				Logger.Error(
					$"Stripe WebHook Error :: Event Parsing Error: {EventUtility.ParseEvent(json).Type} :: {Environment.NewLine}" +
					$"Exception :: HttpStatusCode :: {exception.HttpStatusCode} :: {Environment.NewLine}" +
					$"StripeResponse :: {exception.StripeResponse} :: {Environment.NewLine}" +
					$"StripeError :: {exception.StripeError} :: ");
				return BadRequest();
			}
		}

		private async Task HandleStripeSubscriptionCanceled(Subscription stripeSubscription)
		{
			await ConfigurationBL.MarkUncollectibleSubscriptionAsync(stripeSubscription.Id,
				stripeSubscription.CurrentPeriodEnd);
		}
	}
}
