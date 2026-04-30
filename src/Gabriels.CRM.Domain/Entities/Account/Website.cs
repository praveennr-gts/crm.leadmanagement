namespace Gabriels.CRM.Domain.Entities.Account;

public class Website
{
    public int IdWebsite { get; set; }
    public int ClientIdWebsite { get; set; }
    public string WebsiteUrl { get; set; } = string.Empty;
    public string? VelocityWebsiteUrl { get; set; }
    public string WebsiteName { get; set; } = string.Empty;
    public string? WebsiteDisplayName { get; set; }
    public string? CorpWebsiteAccountHierarchy { get; set; }
}
