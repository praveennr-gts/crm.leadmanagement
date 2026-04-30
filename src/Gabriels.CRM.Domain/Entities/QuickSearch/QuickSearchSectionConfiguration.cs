namespace Gabriels.CRM.Domain.Entities.QuickSearch;

public class QuickSearchSectionConfiguration
{
    public string Name { get; set; } = string.Empty;
    public IEnumerable<QuickSearcherConfiguration> Searchers { get; set; } = [];
}
