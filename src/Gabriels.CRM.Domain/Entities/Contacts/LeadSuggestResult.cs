namespace Gabriels.CRM.Domain.Entities.Contacts;

public class LeadSuggestResult
{
    public int IdLead { get; set; }
    public int IdContact { get; set; }
    public string IdAgent { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
}
