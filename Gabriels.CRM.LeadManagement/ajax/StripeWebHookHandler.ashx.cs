//using System;
//using System.IO;
//using System.Threading.Tasks;
//using System.Web;
//using System.Web.SessionState;
//using Gabriels.CRM.LeadManagement;
//using LeadManagement.ajax;
//using Stripe;

//namespace workspace.Controllers
//{ 
//	/// <summary>
//	/// Summary description for StripePaymentsHandler
//	/// </summary>
//	public class StripeWebHooksHandler : AjaxHandler, IReadOnlySessionState
//	//[Route("api/[controller]")]
//	{
//		//[HttpPost]
//		public override async Task<ProcessActionResult> GetActionResult(string action)
//		{
//			var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

//			try
//			{
//				var stripeEvent = EventUtility.ParseEvent(json);

//				// Handle the event
//				if (stripeEvent.Type == Events.PaymentIntentSucceeded)
//				{
//					var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
//					// Then define and call a method to handle the successful payment intent.
//					// handlePaymentIntentSucceeded(paymentIntent);
//				}
//				else if (stripeEvent.Type == Events.PaymentMethodAttached)
//				{
//					var paymentMethod = stripeEvent.Data.Object as PaymentMethod;
//					// Then define and call a method to handle the successful attachment of a PaymentMethod.
//					// handlePaymentMethodAttached(paymentMethod);
//				}
//				// ... handle other event types
//				else
//				{
//					// Unexpected event type
//					Console.WriteLine("Unhandled event type: {0}", stripeEvent.Type);
//				}
//				return Ok();
//			}
//			catch (StripeException e)
//			{
//				return BadRequest();
//			}
//		}
//	}
//}