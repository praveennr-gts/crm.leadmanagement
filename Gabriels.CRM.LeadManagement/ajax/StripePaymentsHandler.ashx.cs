using LeadManagement.ajax;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Payment;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Common.Logging;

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

		private const string ApiKey =
			"sk_test_51HpJ2yBUmBAZBIgtJ5W0hdIJfzNWY5umo6WcPIyWcFjC3a50lc7b4hVkzitivywLy7ysBDnEScp07MvefW2ikNs600BDb1PwAd";

		//public ILeadBL LeadBL { get; set; }

		public StripePaymentsHandler()
		{
			StripeConfiguration.ApiKey = ApiKey;
		}

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var siteSettings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			switch (action)
			{
				case CreatePropertyWebsiteCheckoutSession:
				{
					var idListing = HttpContext.Current.Request.QueryString.AllKeys.Contains("idListing") &&
					                string.IsNullOrEmpty(HttpContext.Current.Request.QueryString.Get("idListing"))
						? string.Empty
						: HttpContext.Current.Request.QueryString.Get("idListing");

					// get Configuration_PaymentTypes payment type == PropertyWebsite
					var paymentType = new StripePaymentBL().GetConfigurationPaymentType(PaymentType.PropertyWebsite);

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
						Status = false,
						Data = null
					};
				}

				case CreateFullVelocityCheckoutSession:
				{
					// get Configuration_PaymentTypes GetPaymentTypeByProductId with parameter StripeProductId string

					return new ProcessActionResult
					{
						Status = false,
						Data = null
					};
				}

				case OrderSuccess:
				case OrderCancel:
				{
					var sessionId = HttpContext.Current.Request.QueryString.AllKeys.Contains("session_id") &&
					                string.IsNullOrEmpty(HttpContext.Current.Request.QueryString.Get("session_id"))
						? string.Empty
						: HttpContext.Current.Request.QueryString.Get("session_id");

					var sessionService = new SessionService();
					try
					{
						var stripeSession = await sessionService.GetAsync(sessionId);

						var customerService = new CustomerService();
						var customer = await customerService.GetAsync(stripeSession.CustomerId);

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
								link = "https://www.google.com/" //string.Empty
							},
							Message = action == OrderSuccess
								? $"<html><body><h1>Thank you for purchasing Velocity CRM, {customer.Name}!</h1></body></html>"
								: $"<html><body><h1>Payment was unsuccessful. You were not charged.</h1></body></html>"
							//Message = $"<html><body><h1>Congratulations on purchasing your Property Website. Here is the link to your website: [link]</h1></body></html>"
						};
					}
					catch (ArgumentException argumentException)
					{
						ExceptionLogger.LogException(new CRMException($"Stripe session id cannot be null or whitespace: {sessionId}.", argumentException));
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = sessionId,
								customer = string.Empty,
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
						return new ProcessActionResult()
						{
							Status = false,
							Data = new
							{
								id = sessionId,
								customer = string.Empty,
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
	}
}
