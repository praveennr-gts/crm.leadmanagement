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
		
		//public ILeadBL LeadBL { get; set; }

		public StripePaymentsHandler()
		{
			StripeConfiguration.ApiKey = "sk_test_51HpJ2yBUmBAZBIgtJ5W0hdIJfzNWY5umo6WcPIyWcFjC3a50lc7b4hVkzitivywLy7ysBDnEScp07MvefW2ikNs600BDb1PwAd";
		}

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case CreatePropertyWebsiteCheckoutSession:
				{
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
									UnitAmount = 2000,
									Currency = "usd",
									ProductData = new SessionLineItemPriceDataProductDataOptions
									{
										Name = "T-shirt",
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
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							id = session.Id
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

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							id = sessionId, 
							customer = customer,
							modalTitle = "Payment successful",
							//modalTitle = "Payment successful",
							//modalTitle = "Payment error",
							buttonText = "Close"
							//buttonText = "View Website"
							//buttonText = "Retry "
						},
						Message = $"<html><body><h1>Thank you for purchasing Velocity CRM, {customer.Name}!</h1></body></html>"
						//Message = $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: [link]</h1></body></html>"
						//Message = $"<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>"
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
