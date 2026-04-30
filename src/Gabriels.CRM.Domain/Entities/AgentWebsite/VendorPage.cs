namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class VendorPage
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public DateTime? LastUpdated { get; set; }
    public string? PreviewImage { get; set; }
    public string? Source { get; set; }
}
