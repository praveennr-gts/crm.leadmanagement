namespace Gabriels.CRM.Domain.Entities.Utility;

public class TemplatePreviewResult
{
    public string? Html { get; set; }
}

public class DomainCheckResult
{
    public string DomainName { get; set; } = default!;
    public bool IsAvailable { get; set; }
    public string? Message { get; set; }
}

public class SocialCounts
{
    public int IdCampaign { get; set; }
    public int FacebookCount { get; set; }
    public int TwitterCount { get; set; }
    public int LinkedInCount { get; set; }
}

public class CampaignEmailPreview
{
    public int IdCampaignEmail { get; set; }
    public string? Subject { get; set; }
    public string? Html { get; set; }
}
