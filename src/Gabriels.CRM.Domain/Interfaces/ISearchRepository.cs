using Gabriels.CRM.Domain.Entities.QuickSearch;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ISearchRepository
{
    Task<QuickSearchConfiguration> GetQuickSearchConfigurationAsync(int idAppUser, CancellationToken ct = default);
    Task<QuickSearchResult> SearchAsync(string term, int idAppUser, CancellationToken ct = default);
}
