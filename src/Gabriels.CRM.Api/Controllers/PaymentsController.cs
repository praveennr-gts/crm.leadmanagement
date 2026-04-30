using Gabriels.CRM.Application.Commands.Payments;
using Gabriels.CRM.Application.Queries.Payments;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/payments")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class PaymentsController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<PaymentsController> logger) : ControllerBase
{
    // ── Checkout sessions ──────────────────────────────────────────────────

    [HttpPost("checkout/velocity")]
    public async Task<IActionResult> CreateVelocityCheckoutSession([FromBody] VelocityCheckoutRequest request, CancellationToken ct)
    {
        logger.LogInformation("Velocity checkout session by {User}", User.Identity?.Name);
        var result = await mediator.Send(new CreateVelocityCheckoutSessionCommand(
            request.PlanId, request.CouponCode, request.SuccessUrl, request.CancelUrl, currentUser.WebsiteId), ct);
        return Ok(new { sessionId = result.Value.SessionId, url = result.Value.Url });
    }

    [HttpPost("checkout/product")]
    public async Task<IActionResult> ProductCheckout([FromBody] ProductCheckoutRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateProductCheckoutCommand(
            request.PriceId, request.CouponCode, request.SuccessUrl, request.CancelUrl, currentUser.WebsiteId), ct);
        return Ok(new { sessionId = result.Value.SessionId, url = result.Value.Url });
    }

    [HttpGet("checkout/success")]
    public async Task<IActionResult> OrderSuccess([FromQuery] string sessionId, CancellationToken ct)
    {
        await mediator.Send(new HandleOrderSuccessCommand(sessionId), ct);
        return Redirect("/Dashboard");
    }

    [HttpGet("checkout/cancel")]
    public async Task<IActionResult> OrderCancel([FromQuery] string sessionId, CancellationToken ct)
    {
        await mediator.Send(new HandleOrderCancelCommand(sessionId), ct);
        return Redirect("/Dashboard");
    }

    // ── Subscriptions ──────────────────────────────────────────────────────

    [HttpPost("subscriptions/agent-website")]
    public async Task<IActionResult> CreateAgentWebsiteSubscription([FromBody] SubscriptionRequest request, CancellationToken ct)
    {
        logger.LogInformation("Agent website subscription by {User}", User.Identity?.Name);
        var result = await mediator.Send(new CreateAgentWebsiteSubscriptionCommand(
            request.PlanId, request.PaymentMethodId, request.CouponCode, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("subscriptions/broker-website")]
    [Authorize(Roles = "Admin,BrokerAdmin")]
    public async Task<IActionResult> CreateBrokerWebsiteSubscription([FromBody] SubscriptionRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateBrokerWebsiteSubscriptionCommand(
            request.PlanId, request.PaymentMethodId, request.CouponCode, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("subscriptions/property-website")]
    public async Task<IActionResult> CreatePropertyWebsiteSubscription([FromBody] SubscriptionRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreatePropertyWebsiteSubscriptionCommand(
            request.PlanId, request.PaymentMethodId, request.CouponCode, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpDelete("subscriptions/{idSubscription}")]
    public async Task<IActionResult> CancelSubscription(string idSubscription, CancellationToken ct)
    {
        logger.LogInformation("Subscription cancellation {Id} by {User}", idSubscription, User.Identity?.Name);
        await mediator.Send(new CancelSubscriptionCommand(idSubscription), ct);
        return NoContent();
    }

    [HttpPost("subscriptions/agent-website/activate")]
    public async Task<IActionResult> ActivateAgentWebsiteSubscription([FromBody] System.Text.Json.JsonElement request, CancellationToken ct)
    {
        await mediator.Send(new ActivateAgentWebsiteSubscriptionCommand(request, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpPost("subscriptions/agent-website/deactivate")]
    public async Task<IActionResult> DeactivateAgentWebsiteSubscription([FromBody] System.Text.Json.JsonElement request, CancellationToken ct)
    {
        await mediator.Send(new DeactivateAgentWebsiteSubscriptionCommand(request, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("subscriptions")]
    public async Task<IActionResult> GetAllActiveSubscriptions(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllActiveSubscriptionsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Payment methods ────────────────────────────────────────────────────

    [HttpPost("setup-intent")]
    public async Task<IActionResult> CreateSetupIntent(CancellationToken ct)
    {
        var result = await mediator.Send(new CreateSetupIntentCommand(currentUser.WebsiteId), ct);
        return Ok(new { clientSecret = result.Value.ClientSecret });
    }

    [HttpPut("payment-method/default")]
    public async Task<IActionResult> SaveDefaultPaymentMethod([FromBody] SaveDefaultPaymentMethodRequest request, CancellationToken ct)
    {
        await mediator.Send(new SaveDefaultPaymentMethodCommand(request.PaymentMethodId, currentUser.WebsiteId), ct);
        return NoContent();
    }

    [HttpGet("payment-method")]
    public async Task<IActionResult> GetPaymentMethod(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPaymentMethodQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Payment intent status ──────────────────────────────────────────────

    [HttpPost("intent/status")]
    public async Task<IActionResult> UpdatePaymentIntentStatus([FromBody] PaymentIntentStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdatePaymentIntentStatusCommand(request.PaymentIntentId, request.Status), ct);
        return NoContent();
    }

    // ── Promo codes ────────────────────────────────────────────────────────

    [HttpGet("promo-code")]
    public async Task<IActionResult> CheckPromoCode([FromQuery] string code, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckPromoCodeQuery(code), ct);
        var promo = result.Value;
        return Ok(new { valid = promo?.Valid ?? false, discount = promo?.Discount ?? 0 });
    }

    // ── Print orders ───────────────────────────────────────────────────────

    [HttpPost("print/calculate")]
    public async Task<IActionResult> CalculatePrintOrderAmount([FromBody] PrintOrderRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CalculatePrintOrderAmountCommand(
            request.IdPrintTemplate, request.Quantity, request.MailingListOption, currentUser.WebsiteId), ct);
        return Ok(new { amount = result.Value.Amount });
    }

    [HttpPost("print/process")]
    public async Task<IActionResult> ProcessPrintPayment([FromBody] ProcessPrintPaymentRequest request, CancellationToken ct)
    {
        logger.LogInformation("Print payment by {User}, amount {Amount}", User.Identity?.Name, request.Amount);
        await mediator.Send(new ProcessPrintPaymentCommand(
            request.IdPrintOrder, request.Amount, request.CustomerProfileId, request.PaymentProfileId,
            request.CardNumber, request.Expiry, request.Cvv, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("print/payment-profiles")]
    public async Task<IActionResult> GetCustomerPaymentProfiles(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomerPaymentProfilesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record VelocityCheckoutRequest(string PlanId, string? CouponCode, string SuccessUrl, string CancelUrl);
public sealed record ProductCheckoutRequest(string PriceId, string? CouponCode, string SuccessUrl, string CancelUrl);
public sealed record SubscriptionRequest(string PlanId, string? PaymentMethodId, string? CouponCode);
public sealed record SaveDefaultPaymentMethodRequest(string PaymentMethodId);
public sealed record PaymentIntentStatusRequest(string PaymentIntentId, string Status);
public sealed record PrintOrderRequest(int IdPrintTemplate, int Quantity, string? MailingListOption);
public sealed record ProcessPrintPaymentRequest(int IdPrintOrder, decimal Amount, string? CustomerProfileId, string? PaymentProfileId, string? CardNumber, string? Expiry, string? Cvv);
