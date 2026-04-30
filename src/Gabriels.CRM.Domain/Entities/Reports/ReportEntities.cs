namespace Gabriels.CRM.Domain.Entities.Reports;

public class Report
{
    public int IdReport { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool IsActive { get; set; }
}

public class ReportWidgetConfiguration
{
    public int IdWidget { get; set; }
    public int IdReport { get; set; }
    public string WidgetType { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string? Configuration { get; set; }
    public int DisplayOrder { get; set; }
}

public class ReportResult
{
    public int TotalCount { get; set; }
    public string? ColumnsJson { get; set; }
    public string? DataJson { get; set; }
}

public class WidgetData
{
    public int IdWidget { get; set; }
    public string? DataJson { get; set; }
}
