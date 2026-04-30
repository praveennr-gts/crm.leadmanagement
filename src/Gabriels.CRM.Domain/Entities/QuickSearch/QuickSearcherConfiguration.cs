namespace Gabriels.CRM.Domain.Entities.QuickSearch;

public class QuickSearcherConfiguration
{
    public string TypeName { get; set; } = string.Empty;
    public string UrlFormat { get; set; } = string.Empty;
    public IEnumerable<string> Permissions { get; set; } = [];
    public int ResultCount { get; set; }
}
