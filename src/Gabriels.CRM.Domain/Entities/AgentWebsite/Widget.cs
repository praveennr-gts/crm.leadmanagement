namespace Gabriels.CRM.Domain.Entities.AgentWebsite;

public class Widget
{
    public int? Id { get; set; }
    public string WidgetTitle { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Rows { get; set; }
    public string? SortOrder { get; set; }
    public string? DisplayListings { get; set; }
}
