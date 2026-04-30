namespace Gabriels.CRM.Domain.Entities.Users;

public class Payment
{
    public int IdPayment { get; set; }
    public int IdPaymentType { get; set; }
    public string SubscriptionName { get; set; } = string.Empty;
    public string SubscriptionId { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime? SubscriptionEndDate { get; set; }
}
