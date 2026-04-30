namespace Gabriels.CRM.Domain.Entities.QuickSearch;

public class QuickSearchResultSection
{
    public string Name { get; set; } = string.Empty;
    public IEnumerable<QuickSearchResultItem> Results { get; set; } = [];
}
