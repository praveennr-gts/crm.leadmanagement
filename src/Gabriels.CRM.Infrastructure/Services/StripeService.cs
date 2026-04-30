using Gabriels.CRM.Domain.Entities.Payments;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Gabriels.CRM.Infrastructure.Services;

public interface IStripeService
{
    Task<PaymentIntent> CreatePaymentIntentAsync(long amountCents, string currency, string? customerId, CancellationToken ct = default);
    Task<Customer> CreateCustomerAsync(string email, string name, CancellationToken ct = default);
    Task<Customer?> GetCustomerByEmailAsync(string email, CancellationToken ct = default);
    Task<Subscription> CreateSubscriptionAsync(string customerId, string priceId, CancellationToken ct = default);
    Task CancelSubscriptionAsync(string subscriptionId, CancellationToken ct = default);
    Task<CheckoutSession> CreateVelocityCheckoutSessionAsync(string planId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default);
    Task<CheckoutSession> CreateProductCheckoutAsync(string priceId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default);
    Task<PaymentSubscription> CreateAgentWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default);
    Task<PaymentSubscription> CreateBrokerWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default);
    Task<PaymentSubscription> CreatePropertyWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default);
    Task ActivateAgentWebsiteSubscriptionAsync(string activationJson, int idWebsite, CancellationToken ct = default);
    Task DeactivateAgentWebsiteSubscriptionAsync(string deactivationJson, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<PaymentSubscription>> GetAllActiveSubscriptionsAsync(int idWebsite, CancellationToken ct = default);
    Task<SetupIntentResult> CreateSetupIntentAsync(int idWebsite, CancellationToken ct = default);
    Task SaveDefaultPaymentMethodAsync(string paymentMethodId, int idWebsite, CancellationToken ct = default);
    Task<Gabriels.CRM.Domain.Entities.Payments.PaymentMethod?> GetPaymentMethodAsync(int idWebsite, CancellationToken ct = default);
    Task<PromoCode?> CheckPromoCodeAsync(string code, CancellationToken ct = default);
}

public sealed class StripeService : IStripeService
{
    private readonly StripeOptions _opts;

    public StripeService(IOptions<StripeOptions> opts)
    {
        _opts = opts.Value;
        StripeConfiguration.ApiKey = _opts.ApiKey;
    }

    public async Task<PaymentIntent> CreatePaymentIntentAsync(long amountCents, string currency, string? customerId, CancellationToken ct = default)
    {
        var service = new PaymentIntentService();
        return await service.CreateAsync(
            new PaymentIntentCreateOptions { Amount = amountCents, Currency = currency, Customer = customerId },
            cancellationToken: ct);
    }

    public async Task<Customer> CreateCustomerAsync(string email, string name, CancellationToken ct = default)
    {
        var service = new CustomerService();
        return await service.CreateAsync(
            new CustomerCreateOptions { Email = email, Name = name },
            cancellationToken: ct);
    }

    public async Task<Customer?> GetCustomerByEmailAsync(string email, CancellationToken ct = default)
    {
        var service = new CustomerService();
        var customers = await service.ListAsync(new CustomerListOptions { Email = email, Limit = 1 }, cancellationToken: ct);
        return customers.FirstOrDefault();
    }

    public async Task<Subscription> CreateSubscriptionAsync(string customerId, string priceId, CancellationToken ct = default)
    {
        var service = new SubscriptionService();
        return await service.CreateAsync(
            new SubscriptionCreateOptions
            {
                Customer = customerId,
                Items = [new SubscriptionItemOptions { Price = priceId }]
            },
            cancellationToken: ct);
    }

    public async Task CancelSubscriptionAsync(string subscriptionId, CancellationToken ct = default)
    {
        var service = new SubscriptionService();
        await service.CancelAsync(subscriptionId, new SubscriptionCancelOptions(), cancellationToken: ct);
    }

    public async Task<CheckoutSession> CreateVelocityCheckoutSessionAsync(string planId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default)
    {
        var service = new SessionService();
        var opts = new SessionCreateOptions
        {
            Mode = "subscription",
            LineItems = [new SessionLineItemOptions { Price = planId, Quantity = 1 }],
            SuccessUrl = successUrl,
            CancelUrl = cancelUrl,
            Discounts = couponCode != null ? [new SessionDiscountOptions { Coupon = couponCode }] : null
        };
        var session = await service.CreateAsync(opts, cancellationToken: ct);
        return new CheckoutSession { SessionId = session.Id, Url = session.Url ?? string.Empty };
    }

    public async Task<CheckoutSession> CreateProductCheckoutAsync(string priceId, string? couponCode, string successUrl, string cancelUrl, int idWebsite, CancellationToken ct = default)
    {
        var service = new SessionService();
        var opts = new SessionCreateOptions
        {
            Mode = "payment",
            LineItems = [new SessionLineItemOptions { Price = priceId, Quantity = 1 }],
            SuccessUrl = successUrl,
            CancelUrl = cancelUrl,
            Discounts = couponCode != null ? [new SessionDiscountOptions { Coupon = couponCode }] : null
        };
        var session = await service.CreateAsync(opts, cancellationToken: ct);
        return new CheckoutSession { SessionId = session.Id, Url = session.Url ?? string.Empty };
    }

    public async Task<PaymentSubscription> CreateAgentWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default)
        => await CreateSubscriptionInternalAsync(planId, paymentMethodId, couponCode, ct);

    public async Task<PaymentSubscription> CreateBrokerWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default)
        => await CreateSubscriptionInternalAsync(planId, paymentMethodId, couponCode, ct);

    public async Task<PaymentSubscription> CreatePropertyWebsiteSubscriptionAsync(string planId, string? paymentMethodId, string? couponCode, int idWebsite, CancellationToken ct = default)
        => await CreateSubscriptionInternalAsync(planId, paymentMethodId, couponCode, ct);

    private async Task<PaymentSubscription> CreateSubscriptionInternalAsync(string planId, string? paymentMethodId, string? couponCode, CancellationToken ct)
    {
        var service = new SubscriptionService();
        var opts = new SubscriptionCreateOptions
        {
            Items = [new SubscriptionItemOptions { Price = planId }],
            DefaultPaymentMethod = paymentMethodId,
            Coupon = couponCode
        };
        var sub = await service.CreateAsync(opts, cancellationToken: ct);
        return MapSubscription(sub);
    }

    public async Task ActivateAgentWebsiteSubscriptionAsync(string activationJson, int idWebsite, CancellationToken ct = default)
    {
        var doc = System.Text.Json.JsonDocument.Parse(activationJson);
        var subscriptionId = doc.RootElement.GetProperty("subscriptionId").GetString()!;
        var service = new SubscriptionService();
        await service.UpdateAsync(subscriptionId, new SubscriptionUpdateOptions { PauseCollection = null }, cancellationToken: ct);
    }

    public async Task DeactivateAgentWebsiteSubscriptionAsync(string deactivationJson, int idWebsite, CancellationToken ct = default)
    {
        var doc = System.Text.Json.JsonDocument.Parse(deactivationJson);
        var subscriptionId = doc.RootElement.GetProperty("subscriptionId").GetString()!;
        await CancelSubscriptionAsync(subscriptionId, ct);
    }

    public async Task<IReadOnlyList<PaymentSubscription>> GetAllActiveSubscriptionsAsync(int idWebsite, CancellationToken ct = default)
    {
        var service = new SubscriptionService();
        var subs = await service.ListAsync(new SubscriptionListOptions { Status = "active", Limit = 100 }, cancellationToken: ct);
        return subs.Select(MapSubscription).ToList().AsReadOnly();
    }

    public async Task<SetupIntentResult> CreateSetupIntentAsync(int idWebsite, CancellationToken ct = default)
    {
        var service = new SetupIntentService();
        var intent = await service.CreateAsync(new SetupIntentCreateOptions(), cancellationToken: ct);
        return new SetupIntentResult { ClientSecret = intent.ClientSecret ?? string.Empty };
    }

    public async Task SaveDefaultPaymentMethodAsync(string paymentMethodId, int idWebsite, CancellationToken ct = default)
    {
        var service = new PaymentMethodService();
        var pm = await service.GetAsync(paymentMethodId, cancellationToken: ct);
        if (pm.CustomerId != null)
        {
            var customerService = new CustomerService();
            await customerService.UpdateAsync(
                pm.CustomerId,
                new CustomerUpdateOptions { InvoiceSettings = new CustomerInvoiceSettingsOptions { DefaultPaymentMethod = paymentMethodId } },
                cancellationToken: ct);
        }
    }

    public async Task<Domain.Entities.Payments.PaymentMethod?> GetPaymentMethodAsync(int idWebsite, CancellationToken ct = default)
    {
        var service = new PaymentMethodService();
        var methods = await service.ListAsync(new PaymentMethodListOptions { Type = "card", Limit = 1 }, cancellationToken: ct);
        var pm = methods.FirstOrDefault();
        if (pm is null) return null;
        return new Domain.Entities.Payments.PaymentMethod
        {
            PaymentMethodId = pm.Id,
            Brand = pm.Card?.Brand ?? string.Empty,
            Last4 = pm.Card?.Last4 ?? string.Empty,
            ExpMonth = (int)(pm.Card?.ExpMonth ?? 0),
            ExpYear = (int)(pm.Card?.ExpYear ?? 0)
        };
    }

    public async Task<PromoCode?> CheckPromoCodeAsync(string code, CancellationToken ct = default)
    {
        try
        {
            var service = new CouponService();
            var coupon = await service.GetAsync(code, cancellationToken: ct);
            if (coupon is null || !coupon.Valid) return new PromoCode { Valid = false };
            return new PromoCode
            {
                Valid = true,
                CouponId = coupon.Id,
                Discount = coupon.PercentOff ?? (coupon.AmountOff / 100m) ?? 0,
                Description = coupon.Name
            };
        }
        catch (StripeException)
        {
            return new PromoCode { Valid = false };
        }
    }

    private static PaymentSubscription MapSubscription(Subscription sub) => new()
    {
        SubscriptionId = sub.Id,
        PlanId = sub.Items.Data.FirstOrDefault()?.Price.Id ?? string.Empty,
        Status = sub.Status,
        CurrentPeriodEnd = sub.CurrentPeriodEnd
    };
}

