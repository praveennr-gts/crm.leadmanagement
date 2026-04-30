namespace Gabriels.CRM.Domain.Entities.Account;

public class BrokerDomainStatus
{
    public string DomainName { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public string? StatusMessage { get; set; }
}

public class BrokerSslStatus
{
    public bool IsAdded { get; set; }
    public string? TicketStatus { get; set; }
    public string? ExpiryDate { get; set; }
}

public class BrokerLaunchInfo
{
    public bool IsLaunched { get; set; }
    public DateTime? LaunchDate { get; set; }
    public string? LaunchStatus { get; set; }
}

public class BrokerTrialPeriod
{
    public int TrialDays { get; set; }
    public DateOnly? TrialEndDate { get; set; }
    public bool IsTrialActive { get; set; }
}
