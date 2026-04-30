namespace Gabriels.CRM.Domain.Entities.QuickSearch;

public class QuickSearchResult
{
    public IEnumerable<QuickSearchResultSection> Sections { get; set; } = [];
}
