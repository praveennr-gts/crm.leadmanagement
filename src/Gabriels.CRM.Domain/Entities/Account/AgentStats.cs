namespace Gabriels.CRM.Domain.Entities.Account;

public class AgentStats
{
    public int IdAppUser { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int TotalDeals { get; set; }
    public decimal TotalSalesVolume { get; set; }
    public int TotalContacts { get; set; }
    public int TotalLeads { get; set; }
}
