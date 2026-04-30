namespace Gabriels.CRM.Domain.Entities.Contacts;

public class AgentMatchingResidentialBuyers
{
    public int IdAppUser { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public long NumberOfLeads { get; set; }
    public long NumberOfNewLeads { get; set; }
}
