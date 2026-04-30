using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Gabriels.CRM.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Infrastructure.Elasticsearch;

/// <summary>
/// Replaces BaseElasticSearchAccessLayer from the legacy DataAccessLayer.
/// All 7 operations preserved. API changes from NEST 7 → ES Client 8.x applied.
///
/// Key API migrations:
/// - QueryContainerDescriptor → Query.* static factory methods
/// - UpdateAsync generic params now explicit: UpdateAsync&lt;T, TPartial&gt;
/// - Script API: new InlineScript { Source = "..." } replaces .Source().Lang()
/// - JsonNetSerializer gone → System.Text.Json handled by ElasticsearchClientSettings
/// </summary>
public abstract class BaseElasticSearchRepository<T>(
    ElasticsearchClient client,
    string indexName,
    ILogger logger) : IElasticSearchRepository<T>
    where T : class
{
    protected readonly ElasticsearchClient Client = client;
    protected readonly string IndexName = indexName;

    public async Task IndexAsync(T document, string? id = null, CancellationToken ct = default)
    {
        var response = id is not null
            ? await Client.IndexAsync(document, idx => idx.Index(IndexName).Id(id), ct)
            : await Client.IndexAsync(document, idx => idx.Index(IndexName), ct);

        if (!response.IsValidResponse)
            throw new InvalidOperationException($"ES index failed: {response.ElasticsearchServerError?.Error?.Reason}");
    }

    public async Task IndexManyAsync(IEnumerable<T> documents, CancellationToken ct = default)
    {
        var response = await Client.BulkAsync(b => b
            .Index(IndexName)
            .IndexMany(documents), ct);

        if (response.Errors)
        {
            var errors = response.ItemsWithErrors.Select(e => e.Error?.Reason).Where(r => r is not null);
            logger.LogError("ES bulk index had errors: {Errors}", string.Join("; ", errors));
        }
    }

    public async Task UpdateAsync(string id, T document, CancellationToken ct = default)
    {
        var response = await Client.UpdateAsync<T, T>(IndexName, id, u => u.Doc(document), ct);
        if (!response.IsValidResponse)
            throw new InvalidOperationException($"ES update failed: {response.ElasticsearchServerError?.Error?.Reason}");
    }

    public async Task UpdatePartialAsync<TPartial>(
        string id,
        TPartial partialDocument,
        bool upsert = false,
        CancellationToken ct = default)
        where TPartial : class
    {
        var response = await Client.UpdateAsync<T, TPartial>(IndexName, id, u =>
        {
            u.Doc(partialDocument);
            if (upsert) u.Upsert(partialDocument as T ?? default!);
        }, ct);

        if (!response.IsValidResponse)
            throw new InvalidOperationException($"ES partial update failed: {response.ElasticsearchServerError?.Error?.Reason}");
    }

    public async Task UpdateByQueryAsync(string query, string script, CancellationToken ct = default)
    {
        // Painless script preserved — syntax compatible with ES 8.x
        var response = await Client.UpdateByQueryAsync<T>(IndexName, u => u
            .Query(q => q.QueryString(qs => qs.Query(query)))
            .Script(s => s.Source(script)), ct);

        if (response.Failures?.Any() == true)
            logger.LogError("ES update-by-query had failures: {Count}", response.Failures.Count);
    }

    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        var response = await Client.DeleteAsync(IndexName, id, ct);
        if (!response.IsValidResponse && response.Result != Result.NotFound)
            throw new InvalidOperationException($"ES delete failed: {response.ElasticsearchServerError?.Error?.Reason}");
    }

    public async Task DeleteByQueryAsync(string query, CancellationToken ct = default)
    {
        var response = await Client.DeleteByQueryAsync<T>(IndexName, d => d
            .Query(q => q.QueryString(qs => qs.Query(query))), ct);

        if (response.Failures?.Any() == true)
            logger.LogError("ES delete-by-query had failures: {Count}", response.Failures.Count);
    }
}
