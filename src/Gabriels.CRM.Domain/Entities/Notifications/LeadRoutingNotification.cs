namespace Gabriels.CRM.Domain.Entities.Notifications;

public class LeadRoutingNotification
{
    public int IdRouting { get; set; }
    public int IdLead { get; set; }
    public string LeadName { get; set; } = string.Empty;
    public string? AgentName { get; set; }
    public string? Status { get; set; }
    public DateTime DateCreated { get; set; }
}
