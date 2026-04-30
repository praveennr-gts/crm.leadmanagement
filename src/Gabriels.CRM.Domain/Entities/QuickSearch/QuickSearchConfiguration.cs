namespace Gabriels.CRM.Domain.Entities.QuickSearch;

public class QuickSearchConfiguration
{
    public IEnumerable<QuickSearchSectionConfiguration> Sections { get; set; } = [];
    public IEnumerable<QuickLinkConfiguration> QuickLinks { get; set; } = [];
}
