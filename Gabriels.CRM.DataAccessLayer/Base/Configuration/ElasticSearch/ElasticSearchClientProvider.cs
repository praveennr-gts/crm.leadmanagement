using Elasticsearch.Net;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Nest;
using Nest.JsonNetSerializer;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Linq;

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
			var alias = type == ElasticSearchType.Agents ? "agents-global-mls-v1" : _elasticSearchConfigurationProvider.GetAlias(type);
			var uri = new Uri(_elasticSearchConfigurationProvider.GetUri(type));

			var connectionSettings = new ConnectionSettings(
					new SingleNodeConnectionPool(uri),
					(builtin, settings) =>
						new JsonNetSerializer(builtin, settings, () => new JsonSerializerSettings
						{
							NullValueHandling = NullValueHandling.Include,
							DefaultValueHandling = DefaultValueHandling.Include,
							DateFormatString = DateTimeFormats.ESDateFormatString
						},
						resolver => resolver.NamingStrategy = new DefaultNamingStrategy()
					))
				.DefaultIndex(alias.Contains(",") ? alias.Split(',').Select(i => i.Trim()).ToArray().First() : alias)
				.DisableDirectStreaming();
				// TODO: Modify the following line for ES timeout.
				//.RequestTimeout(TimeSpan.FromSeconds(30));

			return new ElasticClient(connectionSettings);
		}
	}
}
