namespace Gabriels.CRM.Domain.Entities.QuickSearch;

public class QuickLinkConfiguration
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public IEnumerable<string> Permissions { get; set; } = [];
}
