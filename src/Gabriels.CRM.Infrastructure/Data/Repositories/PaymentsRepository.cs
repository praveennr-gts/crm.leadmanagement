using Dapper;
using Gabriels.CRM.Domain.Entities.Payments;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Services;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class PaymentsRepository(
    IDbConnectionFactory connectionFactory,
    IStripeService stripeService,
    IAuthorizeNetService authorizeNetService,
    IOptions<CrmOptions> opts) : IPaymentsRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<CheckoutSession> CreateVelocityCheckoutSessionAsync(string planId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.CreateVelocityCheckoutSessionAsync(planId, couponCode, successUrl, cancelUrl, idWebsite, ct);
    }

    public async Task<CheckoutSession> CreateProductCheckoutAsync(string priceId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.CreateProductCheckoutAsync(priceId, couponCode, successUrl, cancelUrl, idWebsite, ct);
    }

    public async Task HandleOrderSuccessAsync(string sessionId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_HandleOrderSuccess",
            new { SessionId = sessionId },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task HandleOrderCancelAsync(string sessionId, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_HandleOrderCancel",
            new { SessionId = sessionId },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<PaymentSubscription> CreateAgentWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.CreateAgentWebsiteSubscriptionAsync(planId, paymentMethodId, couponCode, idWebsite, ct);
    }

    public async Task<PaymentSubscription> CreateBrokerWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.CreateBrokerWebsiteSubscriptionAsync(planId, paymentMethodId, couponCode, idWebsite, ct);
    }

    public async Task<PaymentSubscription> CreatePropertyWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.CreatePropertyWebsiteSubscriptionAsync(planId, paymentMethodId, couponCode, idWebsite, ct);
    }

    public async Task CancelSubscriptionAsync(string idSubscription, CancellationToken ct = default)
    {
        await stripeService.CancelSubscriptionAsync(idSubscription, ct);
    }

    public async Task ActivateAgentWebsiteSubscriptionAsync(string activationJson, int idWebsite, CancellationToken ct = default)
    {
        await stripeService.ActivateAgentWebsiteSubscriptionAsync(activationJson, idWebsite, ct);
    }

    public async Task DeactivateAgentWebsiteSubscriptionAsync(string deactivationJson, int idWebsite, CancellationToken ct = default)
    {
        await stripeService.DeactivateAgentWebsiteSubscriptionAsync(deactivationJson, idWebsite, ct);
    }

    public async Task<IReadOnlyList<PaymentSubscription>> GetAllActiveSubscriptionsAsync(int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.GetAllActiveSubscriptionsAsync(idWebsite, ct);
    }

    public async Task<SetupIntentResult> CreateSetupIntentAsync(int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.CreateSetupIntentAsync(idWebsite, ct);
    }

    public async Task SaveDefaultPaymentMethodAsync(string paymentMethodId, int idWebsite, CancellationToken ct = default)
    {
        await stripeService.SaveDefaultPaymentMethodAsync(paymentMethodId, idWebsite, ct);
    }

    public async Task<PaymentMethod?> GetPaymentMethodAsync(int idWebsite, CancellationToken ct = default)
    {
        return await stripeService.GetPaymentMethodAsync(idWebsite, ct);
    }

    public async Task UpdatePaymentIntentStatusAsync(string paymentIntentId, string status, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdatePaymentIntentStatus",
            new { PaymentIntentId = paymentIntentId, Status = status },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<PromoCode?> CheckPromoCodeAsync(string code, CancellationToken ct = default)
    {
        return await stripeService.CheckPromoCodeAsync(code, ct);
    }

    public async Task<PrintOrderAmount> CalculatePrintOrderAmountAsync(int idPrintTemplate, int quantity, string? mailingListOption, int idWebsite, CancellationToken ct = default)
    {
        return await authorizeNetService.CalculatePrintOrderAmountAsync(idPrintTemplate, quantity, mailingListOption, idWebsite, ct);
    }

    public async Task ProcessPrintPaymentAsync(int idPrintOrder, decimal amount, string? customerProfileId, string? paymentProfileId, string? cardNumber, string? expiry, string? cvv, int idWebsite, CancellationToken ct = default)
    {
        await authorizeNetService.ProcessPrintPaymentAsync(idPrintOrder, amount, customerProfileId, paymentProfileId, cardNumber, expiry, cvv, idWebsite, ct);
    }

    public async Task<IReadOnlyList<CustomerPaymentProfile>> GetCustomerPaymentProfilesAsync(int idWebsite, CancellationToken ct = default)
    {
        return await authorizeNetService.GetCustomerPaymentProfilesAsync(idWebsite, ct);
    }
}
