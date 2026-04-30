namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class Section
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string? PreviewImage { get; set; }
    public bool IsPlaceholder { get; set; }
    public bool FixedSection { get; set; }
    public int Order { get; set; }
    public int OriginalOrder { get; set; }
    public bool Enabled { get; set; }
}
