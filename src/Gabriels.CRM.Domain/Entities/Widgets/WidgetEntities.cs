namespace Gabriels.CRM.Domain.Entities.Widgets;

public class CustomWidget
{
    public int IdWidget { get; set; }
    public int IdWidgetTemplate { get; set; }
    public string Title { get; set; } = default!;
    public string? Configuration { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }
}

public class CustomWidgetTemplate
{
    public int IdWidgetTemplate { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DefaultConfiguration { get; set; }
}
