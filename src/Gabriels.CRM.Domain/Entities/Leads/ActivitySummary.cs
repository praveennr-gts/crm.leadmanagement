namespace Gabriels.CRM.Domain.Entities.Leads;

public class ActivitySummary
{
    public string Name { get; set; } = string.Empty;
    public string Activity { get; set; } = string.Empty;
    public int Count { get; set; }
    public int LeadCount { get; set; }
}
