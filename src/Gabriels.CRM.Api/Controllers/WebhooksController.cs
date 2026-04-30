using Gabriels.CRM.Shared.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces StripeWebHookController + AuthorizeNet webhook handling from legacy ApplicationService.
/// Stripe and Authorize.Net webhooks unified under one controller.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class WebhooksController(
    IOptions<StripeOptions> stripeOpts,
    ILogger<WebhooksController> logger) : ControllerBase
{
    [HttpPost("stripe")]
    [AllowAnonymous]
    public async Task<IActionResult> StripeWebhook(CancellationToken ct)
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync(ct);

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                stripeOpts.Value.WebhookSecret);

            logger.LogInformation("Stripe webhook received: {EventType}", stripeEvent.Type);

            switch (stripeEvent.Type)
            {
                case "payment_intent.succeeded":
                    var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    logger.LogInformation("Payment succeeded: {Id}", paymentIntent?.Id);
                    break;

                case "customer.subscription.created":
                case "customer.subscription.updated":
                    var subscription = stripeEvent.Data.Object as Subscription;
                    logger.LogInformation("Subscription event {Type}: {Id}", stripeEvent.Type, subscription?.Id);
                    break;

                case "customer.subscription.deleted":
                    var cancelledSub = stripeEvent.Data.Object as Subscription;
                    logger.LogInformation("Subscription cancelled: {Id}", cancelledSub?.Id);
                    break;

                case "invoice.payment_failed":
                    var invoice = stripeEvent.Data.Object as Invoice;
                    logger.LogWarning("Invoice payment failed: {Id}", invoice?.Id);
                    break;

                default:
                    logger.LogDebug("Unhandled Stripe event: {EventType}", stripeEvent.Type);
                    break;
            }

            return Ok();
        }
        catch (StripeException ex)
        {
            logger.LogError(ex, "Stripe webhook signature validation failed");
            return BadRequest();
        }
    }

    [HttpPost("authorizenet")]
    [AllowAnonymous]
    public IActionResult AuthorizeNet([FromBody] System.Text.Json.JsonElement payload)
    {
        logger.LogInformation("Authorize.Net webhook received: {EventType}",
            payload.TryGetProperty("eventType", out var et) ? et.GetString() : "unknown");
        return Ok();
    }
}
