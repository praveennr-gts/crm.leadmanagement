using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Infrastructure.Elasticsearch;

public sealed class GenericElasticSearchRepository<T>(
    ElasticsearchClient client,
    ILogger<GenericElasticSearchRepository<T>> logger)
    : BaseElasticSearchRepository<T>(client, typeof(T).Name.ToLowerInvariant(), logger)
    where T : class
{
}
