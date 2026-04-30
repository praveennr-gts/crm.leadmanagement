using Gabriels.CRM.Domain.Entities.Payments;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Payments;

// ── Checkout sessions ──────────────────────────────────────────────────────

public sealed record CreateVelocityCheckoutSessionCommand(
    string PlanId, string? CouponCode, string SuccessUrl, string CancelUrl, int IdWebsite)
    : IRequest<Result<CheckoutSession>>;

public sealed class CreateVelocityCheckoutSessionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CreateVelocityCheckoutSessionCommand, Result<CheckoutSession>>
{
    public async Task<Result<CheckoutSession>> Handle(CreateVelocityCheckoutSessionCommand cmd, CancellationToken ct)
    {
        var session = await repository.CreateVelocityCheckoutSessionAsync(cmd.PlanId, cmd.CouponCode, cmd.SuccessUrl, cmd.CancelUrl, cmd.IdWebsite, ct);
        return Result.Success(session);
    }
}

public sealed record CreateProductCheckoutCommand(
    string PriceId, string? CouponCode, string SuccessUrl, string CancelUrl, int IdWebsite)
    : IRequest<Result<CheckoutSession>>;

public sealed class CreateProductCheckoutCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CreateProductCheckoutCommand, Result<CheckoutSession>>
{
    public async Task<Result<CheckoutSession>> Handle(CreateProductCheckoutCommand cmd, CancellationToken ct)
    {
        var session = await repository.CreateProductCheckoutAsync(cmd.PriceId, cmd.CouponCode, cmd.SuccessUrl, cmd.CancelUrl, cmd.IdWebsite, ct);
        return Result.Success(session);
    }
}

public sealed record HandleOrderSuccessCommand(string SessionId) : IRequest<Result>;

public sealed class HandleOrderSuccessCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<HandleOrderSuccessCommand, Result>
{
    public async Task<Result> Handle(HandleOrderSuccessCommand cmd, CancellationToken ct)
    {
        await repository.HandleOrderSuccessAsync(cmd.SessionId, ct);
        return Result.Success();
    }
}

public sealed record HandleOrderCancelCommand(string SessionId) : IRequest<Result>;

public sealed class HandleOrderCancelCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<HandleOrderCancelCommand, Result>
{
    public async Task<Result> Handle(HandleOrderCancelCommand cmd, CancellationToken ct)
    {
        await repository.HandleOrderCancelAsync(cmd.SessionId, ct);
        return Result.Success();
    }
}

// ── Subscriptions ──────────────────────────────────────────────────────────

public sealed record CreateAgentWebsiteSubscriptionCommand(
    string PlanId, string? PaymentMethodId, string? CouponCode, int IdWebsite)
    : IRequest<Result<PaymentSubscription>>;

public sealed class CreateAgentWebsiteSubscriptionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CreateAgentWebsiteSubscriptionCommand, Result<PaymentSubscription>>
{
    public async Task<Result<PaymentSubscription>> Handle(CreateAgentWebsiteSubscriptionCommand cmd, CancellationToken ct)
        => Result.Success(await repository.CreateAgentWebsiteSubscriptionAsync(cmd.PlanId, cmd.PaymentMethodId, cmd.CouponCode, cmd.IdWebsite, ct));
}

public sealed record CreateBrokerWebsiteSubscriptionCommand(
    string PlanId, string? PaymentMethodId, string? CouponCode, int IdWebsite)
    : IRequest<Result<PaymentSubscription>>;

public sealed class CreateBrokerWebsiteSubscriptionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CreateBrokerWebsiteSubscriptionCommand, Result<PaymentSubscription>>
{
    public async Task<Result<PaymentSubscription>> Handle(CreateBrokerWebsiteSubscriptionCommand cmd, CancellationToken ct)
        => Result.Success(await repository.CreateBrokerWebsiteSubscriptionAsync(cmd.PlanId, cmd.PaymentMethodId, cmd.CouponCode, cmd.IdWebsite, ct));
}

public sealed record CreatePropertyWebsiteSubscriptionCommand(
    string PlanId, string? PaymentMethodId, string? CouponCode, int IdWebsite)
    : IRequest<Result<PaymentSubscription>>;

public sealed class CreatePropertyWebsiteSubscriptionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CreatePropertyWebsiteSubscriptionCommand, Result<PaymentSubscription>>
{
    public async Task<Result<PaymentSubscription>> Handle(CreatePropertyWebsiteSubscriptionCommand cmd, CancellationToken ct)
        => Result.Success(await repository.CreatePropertyWebsiteSubscriptionAsync(cmd.PlanId, cmd.PaymentMethodId, cmd.CouponCode, cmd.IdWebsite, ct));
}

public sealed record CancelSubscriptionCommand(string IdSubscription) : IRequest<Result>;

public sealed class CancelSubscriptionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CancelSubscriptionCommand, Result>
{
    public async Task<Result> Handle(CancelSubscriptionCommand cmd, CancellationToken ct)
    {
        await repository.CancelSubscriptionAsync(cmd.IdSubscription, ct);
        return Result.Success();
    }
}

public sealed record ActivateAgentWebsiteSubscriptionCommand(JsonElement Request, int IdWebsite) : IRequest<Result>;

public sealed class ActivateAgentWebsiteSubscriptionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<ActivateAgentWebsiteSubscriptionCommand, Result>
{
    public async Task<Result> Handle(ActivateAgentWebsiteSubscriptionCommand cmd, CancellationToken ct)
    {
        await repository.ActivateAgentWebsiteSubscriptionAsync(cmd.Request.GetRawText(), cmd.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record DeactivateAgentWebsiteSubscriptionCommand(JsonElement Request, int IdWebsite) : IRequest<Result>;

public sealed class DeactivateAgentWebsiteSubscriptionCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<DeactivateAgentWebsiteSubscriptionCommand, Result>
{
    public async Task<Result> Handle(DeactivateAgentWebsiteSubscriptionCommand cmd, CancellationToken ct)
    {
        await repository.DeactivateAgentWebsiteSubscriptionAsync(cmd.Request.GetRawText(), cmd.IdWebsite, ct);
        return Result.Success();
    }
}

// ── Payment methods ────────────────────────────────────────────────────────

public sealed record CreateSetupIntentCommand(int IdWebsite) : IRequest<Result<SetupIntentResult>>;

public sealed class CreateSetupIntentCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CreateSetupIntentCommand, Result<SetupIntentResult>>
{
    public async Task<Result<SetupIntentResult>> Handle(CreateSetupIntentCommand cmd, CancellationToken ct)
        => Result.Success(await repository.CreateSetupIntentAsync(cmd.IdWebsite, ct));
}

public sealed record SaveDefaultPaymentMethodCommand(string PaymentMethodId, int IdWebsite) : IRequest<Result>;

public sealed class SaveDefaultPaymentMethodCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<SaveDefaultPaymentMethodCommand, Result>
{
    public async Task<Result> Handle(SaveDefaultPaymentMethodCommand cmd, CancellationToken ct)
    {
        await repository.SaveDefaultPaymentMethodAsync(cmd.PaymentMethodId, cmd.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record UpdatePaymentIntentStatusCommand(string PaymentIntentId, string Status) : IRequest<Result>;

public sealed class UpdatePaymentIntentStatusCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<UpdatePaymentIntentStatusCommand, Result>
{
    public async Task<Result> Handle(UpdatePaymentIntentStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdatePaymentIntentStatusAsync(cmd.PaymentIntentId, cmd.Status, ct);
        return Result.Success();
    }
}

// ── Print orders ───────────────────────────────────────────────────────────

public sealed record CalculatePrintOrderAmountCommand(
    int IdPrintTemplate, int Quantity, string? MailingListOption, int IdWebsite)
    : IRequest<Result<PrintOrderAmount>>;

public sealed class CalculatePrintOrderAmountCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<CalculatePrintOrderAmountCommand, Result<PrintOrderAmount>>
{
    public async Task<Result<PrintOrderAmount>> Handle(CalculatePrintOrderAmountCommand cmd, CancellationToken ct)
        => Result.Success(await repository.CalculatePrintOrderAmountAsync(cmd.IdPrintTemplate, cmd.Quantity, cmd.MailingListOption, cmd.IdWebsite, ct));
}

public sealed record ProcessPrintPaymentCommand(
    int IdPrintOrder, decimal Amount, string? CustomerProfileId, string? PaymentProfileId,
    string? CardNumber, string? Expiry, string? Cvv, int IdWebsite)
    : IRequest<Result>;

public sealed class ProcessPrintPaymentCommandHandler(IPaymentsRepository repository)
    : IRequestHandler<ProcessPrintPaymentCommand, Result>
{
    public async Task<Result> Handle(ProcessPrintPaymentCommand cmd, CancellationToken ct)
    {
        await repository.ProcessPrintPaymentAsync(cmd.IdPrintOrder, cmd.Amount, cmd.CustomerProfileId, cmd.PaymentProfileId, cmd.CardNumber, cmd.Expiry, cmd.Cvv, cmd.IdWebsite, ct);
        return Result.Success();
    }
}
