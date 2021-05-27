using LeadManagement.ajax;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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

		//[HttpGet("/order/success")]
		private const string OrderSuccess = "OrderSuccess";
		private const string OrderCancel = "OrderCancel";
		private const string ApiKey = "sk_test_51HpJ2yBUmBAZBIgtJ5W0hdIJfzNWY5umo6WcPIyWcFjC3a50lc7b4hVkzitivywLy7ysBDnEScp07MvefW2ikNs600BDb1PwAd";

		//public ILeadBL LeadBL { get; set; }

		public StripePaymentsHandler()
		{
			StripeConfiguration.ApiKey = ApiKey;
		}

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case CreatePropertyWebsiteCheckoutSession:
				{
					var idListing = string.IsNullOrEmpty(ActionParameters.GetString("idListing"))
						? string.Empty
						: ActionParameters.GetString("idListing");

					// get Configuration_PaymentTypes payment type == PropertyWebsite
					var options = new SessionCreateOptions
					{
						PaymentMethodTypes = new List<string>
						{
							"card",
						},
						LineItems = new List<SessionLineItemOptions>
						{
							new SessionLineItemOptions
							{
								PriceData = new SessionLineItemPriceDataOptions
								{
									UnitAmount = 500,
									Currency = "usd",
									ProductData = new SessionLineItemPriceDataProductDataOptions
									{
										Name = "Property Website",
									},

								},
								Quantity = 1,
							},
						},
						Mode = "payment",
						SuccessUrl = "https://example.com/success?session_id={CHECKOUT_SESSION_ID}",
						CancelUrl = "https://example.com/cancel?session_id={CHECKOUT_SESSION_ID}",
					};
					
					var service = new SessionService();
					var session = await service.CreateAsync(options);

						// add Payments_Logs entry
						// IdAppUser, IdPaymentType, idListing, session.Id

						return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							sessionId = session.Id,
							stripeKey = ApiKey
						}
					};
				}

				case CreateAgentWebsiteCheckoutSession:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = null
					};
				}

				case CreateFullVelocityCheckoutSession:
				{
					// get Configuration_PaymentTypes GetPaymentTypeByProductId with parameter StripeProductId string

					return new ProcessActionResult
					{
						Status = true,
						Data = null
					};
				}

				case OrderSuccess:
				case OrderCancel:
				{
					var sessionId = string.IsNullOrEmpty(ActionParameters.GetString("session_id"))
						? string.Empty
						: ActionParameters.GetString("session_id");

					var sessionService = new SessionService();
					var session = await sessionService.GetAsync(sessionId);

					var customerService = new CustomerService();
					var customer = await customerService.GetAsync(session.CustomerId);
					
					// get Payments_Logs entry by session.Id
					// IdAppUser, IdPaymentType, IdListing 

					// update Payments_Logs entry by session.Id
					// session.PaymentIntentId
					// session.PaymentIntent.Status
					// session.PaymentStatus
					// session.PaymentIntent.Invoice.Id
					// session.PaymentIntent.Invoice.Status

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							id = sessionId,
							customer = customer,
							modalTitle = action == OrderSuccess ? "Payment successful" : "Payment error",
							buttonText = action == OrderSuccess ? "View Website" : "Retry",
							link = string.Empty
						},
						Message = action == OrderSuccess
							? $"<html><body><h1>Thank you for purchasing Velocity CRM, {customer.Name}!</h1></body></html>"
							: $"<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>"
						//Message = $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: [link]</h1></body></html>"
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
