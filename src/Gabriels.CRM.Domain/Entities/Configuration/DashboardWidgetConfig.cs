namespace Gabriels.CRM.Domain.Entities.Configuration;

public class DashboardWidgetConfig
{
    public string Type { get; set; } = string.Empty;
    public IEnumerable<string> Permissions { get; set; } = [];
    public string FeatureFlag { get; set; } = string.Empty;
    public string Layout { get; set; } = string.Empty;
}
