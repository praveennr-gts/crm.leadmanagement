namespace Gabriels.CRM.Domain.Entities.Payments;

public class CheckoutSession
{
    public string SessionId { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

public class PaymentSubscription
{
    public string SubscriptionId { get; set; } = string.Empty;
    public string PlanId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? CurrentPeriodEnd { get; set; }
}

public class PaymentMethod
{
    public string PaymentMethodId { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Last4 { get; set; } = string.Empty;
    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }
    public bool IsDefault { get; set; }
}

public class SetupIntentResult
{
    public string ClientSecret { get; set; } = string.Empty;
}

public class PromoCode
{
    public bool Valid { get; set; }
    public decimal Discount { get; set; }
    public string? CouponId { get; set; }
    public string? Description { get; set; }
}

public class PrintOrderAmount
{
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

public class CustomerPaymentProfile
{
    public string CustomerProfileId { get; set; } = string.Empty;
    public string PaymentProfileId { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public string Last4 { get; set; } = string.Empty;
    public string ExpirationDate { get; set; } = string.Empty;
}
