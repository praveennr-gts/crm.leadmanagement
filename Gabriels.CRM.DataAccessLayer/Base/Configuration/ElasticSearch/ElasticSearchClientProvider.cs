using Elasticsearch.Net;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Nest;
using Nest.JsonNetSerializer;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.ElasticSearch
{
	class ElasticSearchClientProvider: IElasticSearchClientProvider
	{
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;

		public ElasticSearchClientProvider(IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
		}

		public ElasticClient GetClient()
		{
			var connectionSettings = new ConnectionSettings(new SingleNodeConnectionPool(
						new Uri(_elasticSearchConfigurationProvider.Uri)),
					(builtin, settings) =>
						new JsonNetSerializer(builtin, settings, () => new JsonSerializerSettings
							{
								NullValueHandling = NullValueHandling.Ignore,
								DefaultValueHandling = DefaultValueHandling.Ignore,
								DateFormatString = DateTimeFormats.ESDateFormatString
							},
							resolver => resolver.NamingStrategy = new SnakeCaseNamingStrategy()
						))
				.DefaultIndex(_elasticSearchConfigurationProvider.Alias)
				.DisableDirectStreaming();
				//.EnableDebugMode().PrettyJson();

			return new ElasticClient(connectionSettings);
		}
	}
}
