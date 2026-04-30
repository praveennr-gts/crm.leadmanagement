namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class HomePageTemplate
{
    public int IdTemplate { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? PreviewUrl { get; set; }
    public string? TemplateData { get; set; }
    public int? IdCategory { get; set; }
}
