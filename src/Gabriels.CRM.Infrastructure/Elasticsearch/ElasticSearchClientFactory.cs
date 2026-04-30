using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Serialization;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gabriels.CRM.Infrastructure.Elasticsearch;

/// <summary>
/// Replaces ElasticSearchClientProvider (NEST 7.x) with Elastic.Clients.Elasticsearch 8.x.
/// BREAKING CHANGES from NEST 7:
/// - ConnectionSettings → ElasticsearchClientSettings
/// - JsonNetSerializer removed → System.Text.Json (DefaultSourceSerializer)
/// - DateFormatString moved to serializer options
/// - DisableDirectStreaming() preserved for debugging
/// </summary>
public static class ElasticSearchClientFactory
{
    public static ElasticsearchClient Create(ElasticsearchOptions opts)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
            }
        };

        var settings = new ElasticsearchClientSettings(new Uri(opts.Uri))
            .DefaultIndex(opts.DefaultAlias.HasValue() ? opts.DefaultAlias : opts.IndexPrefix)
            .DisableDirectStreaming()
            .EnableDebugMode();

        if (!string.IsNullOrEmpty(opts.Username) && !string.IsNullOrEmpty(opts.Password))
            settings.Authentication(new Elastic.Transport.BasicAuthentication(opts.Username, opts.Password));

        return new ElasticsearchClient(settings);
    }
}

internal static class StringHelper
{
    public static bool HasValue(this string? s) => !string.IsNullOrWhiteSpace(s);
}
