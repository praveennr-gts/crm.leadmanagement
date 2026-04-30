namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class AgentWebsitePublishStatus
{
    public bool IsPublishEnabled { get; set; }
    public bool IsPurchaseEnabled { get; set; }
    public DateTime? LastPublishDate { get; set; }
}
