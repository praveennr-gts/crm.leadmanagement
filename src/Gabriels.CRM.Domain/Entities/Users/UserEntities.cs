namespace Gabriels.CRM.Domain.Entities.Users;

public class UserRole
{
    public int IdRole { get; set; }
    public string RoleName { get; set; } = string.Empty;
}

public class UserSubscription
{
    public string IdSubscription { get; set; } = string.Empty;
    public string PlanId { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? CurrentPeriodEnd { get; set; }
}

public class RecurringPayment
{
    public string IdSubscription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "usd";
    public string Interval { get; set; } = string.Empty;
    public DateTimeOffset? NextPaymentDate { get; set; }
}

public class UserMessage
{
    public int IdMessage { get; set; }
    public string Content { get; set; } = string.Empty;
    public int IdSender { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public DateTime DateSent { get; set; }
    public bool IsRead { get; set; }
}

public class TempAuthToken
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class CustomerDocumentType
{
    public int IdDocumentType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UtilityServiceContext
{
    public int IdWebsite { get; set; }
    public string WebsiteName { get; set; } = string.Empty;
    public string? ApiEndpoint { get; set; }
    public string? ServiceToken { get; set; }
}

public class DomainStatus
{
    public string SubDomainName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsPropagated { get; set; }
    public string? StatusMessage { get; set; }
}
