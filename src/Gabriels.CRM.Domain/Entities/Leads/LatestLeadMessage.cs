using Gabriels.CRM.Domain.Enums;

namespace Gabriels.CRM.Domain.Entities.Leads;

public class LatestLeadMessage
{
    public string Name { get; set; } = string.Empty;
    public int? IdLead { get; set; }
    public int? IdContact { get; set; }
    public string Message { get; set; } = string.Empty;
    public RecordType RecordType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string IdRecord { get; set; } = string.Empty;
    public string SEOUrl { get; set; } = string.Empty;
    public string LeadAggregationSource { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
    public string PropertyAddress { get; set; } = string.Empty;
    public string ListingDetails { get; set; } = string.Empty;
    public bool? IsFollowUpEmailSent { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
}
