using Gabriels.CRM.Domain.Entities.Payments;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IPaymentsRepository
{
    Task<CheckoutSession> CreateVelocityCheckoutSessionAsync(string planId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default);
    Task<CheckoutSession> CreateProductCheckoutAsync(string priceId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default);
    Task HandleOrderSuccessAsync(string sessionId, CancellationToken ct = default);
    Task HandleOrderCancelAsync(string sessionId, CancellationToken ct = default);
    Task<PaymentSubscription> CreateAgentWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default);
    Task<PaymentSubscription> CreateBrokerWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default);
    Task<PaymentSubscription> CreatePropertyWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default);
    Task CancelSubscriptionAsync(string idSubscription, CancellationToken ct = default);
    Task ActivateAgentWebsiteSubscriptionAsync(string activationJson, int idWebsite, CancellationToken ct = default);
    Task DeactivateAgentWebsiteSubscriptionAsync(string deactivationJson, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PaymentSubscription>> GetAllActiveSubscriptionsAsync(int idWebsite, CancellationToken ct = default);
    Task<SetupIntentResult> CreateSetupIntentAsync(int idWebsite, CancellationToken ct = default);
    Task SaveDefaultPaymentMethodAsync(string paymentMethodId, int idWebsite, CancellationToken ct = default);
    Task<PaymentMethod?> GetPaymentMethodAsync(int idWebsite, CancellationToken ct = default);
    Task UpdatePaymentIntentStatusAsync(string paymentIntentId, string status, CancellationToken ct = default);
    Task<PromoCode?> CheckPromoCodeAsync(string code, CancellationToken ct = default);
    Task<PrintOrderAmount> CalculatePrintOrderAmountAsync(int idPrintTemplate, int quantity, string? mailingListOption, int idWebsite, CancellationToken ct = default);
    Task ProcessPrintPaymentAsync(int idPrintOrder, decimal amount, string? customerProfileId, string? paymentProfileId, string? cardNumber, string? expiry, string? cvv, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerPaymentProfile>> GetCustomerPaymentProfilesAsync(int idWebsite, CancellationToken ct = default);
}
