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
	using Gabriels.CRM.Common.Entities.Enums;

	internal class ElasticSearchClientProvider: IElasticSearchClientProvider
	{
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;

		public ElasticSearchClientProvider(IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
		}

		public ElasticClient GetClient(ElasticSearchType type = ElasticSearchType.Contacts)
		{
			var connectionSettings = new ConnectionSettings(
					new SingleNodeConnectionPool(new Uri(_elasticSearchConfigurationProvider.GetUri(type))),
					(builtin, settings) =>
						new JsonNetSerializer(builtin, settings, () => new JsonSerializerSettings
							{
								NullValueHandling = NullValueHandling.Include,
								DefaultValueHandling = DefaultValueHandling.Include,
								DateFormatString = DateTimeFormats.ESDateFormatString
							},
							resolver => resolver.NamingStrategy = new DefaultNamingStrategy()
						))
				.DefaultIndex(_elasticSearchConfigurationProvider.GetAlias(type))
				.DisableDirectStreaming();
				//.EnableDebugMode().PrettyJson();

			return new ElasticClient(connectionSettings);
		}
	}
}
