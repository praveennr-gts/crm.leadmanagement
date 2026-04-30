namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactActivity
{
    public int IdLeadActivity { get; set; }
    public int Type { get; set; }
    public string DisplayType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string IdAgent { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string ActivityDoneBy { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string ValidationStatus { get; set; } = string.Empty;
    public int IdCampaignEmail { get; set; }
    public int IdDripEmail { get; set; }
    public bool HasEmailPreviewData { get; set; }
    public bool AllowsReply { get; set; }
    public int DaysNoAction { get; set; }
}
