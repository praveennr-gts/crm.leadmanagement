namespace Gabriels.CRM.Domain.Interfaces;

/// <summary>
/// Replaces BaseElasticSearchAccessLayer interface from the legacy DataAccessLayerContracts.
/// All 7 ES operations preserved exactly.
/// </summary>
public interface IElasticSearchRepository<T> where T : class
{
    Task IndexAsync(T document, string? id = null, CancellationToken ct = default);
    Task IndexManyAsync(IEnumerable<T> documents, CancellationToken ct = default);
    Task UpdateAsync(string id, T document, CancellationToken ct = default);
    Task UpdatePartialAsync<TPartial>(string id, TPartial partialDocument, bool upsert = false, CancellationToken ct = default) where TPartial : class;
    Task UpdateByQueryAsync(string query, string script, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
    Task DeleteByQueryAsync(string query, CancellationToken ct = default);
}

public interface IListingElasticSearchRepository : IElasticSearchRepository<object>
{
    Task<IReadOnlyList<TResult>> SearchAsync<TResult>(
        ListingSearchCriteria criteria,
        CancellationToken ct = default) where TResult : class;
}

public sealed class ListingSearchCriteria
{
    public int[]? AgentIds { get; init; }
    public string[]? Channels { get; init; }
    public string[]? PropertyTypes { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public decimal? MinLotSize { get; init; }
    public decimal? MaxLotSize { get; init; }
    public decimal? MinAcreage { get; init; }
    public decimal? MaxAcreage { get; init; }
    public int[]? AccountsHierarchy { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;
}
