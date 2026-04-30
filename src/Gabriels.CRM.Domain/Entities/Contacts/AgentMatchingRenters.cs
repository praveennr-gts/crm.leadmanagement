namespace Gabriels.CRM.Domain.Entities.Contacts;

public class AgentMatchingRenters
{
    public int IdAppUser { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public long NumberOfRenters { get; set; }
    public long NumberOfNewRenters { get; set; }
}
