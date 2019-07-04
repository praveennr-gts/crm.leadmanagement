using Elasticsearch.Net;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Nest;
using Nest.JsonNetSerializer;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.ElasticSearch
{
	class ElasticSearchClientProvider: IElasticSearchClientProvider
	{
		private IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;

		public ElasticSearchClientProvider(IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
		}

		public ElasticClient GetClient(ElasticSearchType type = ElasticSearchType.Contacts)
		{
			var connectionSettings = new ConnectionSettings(new SingleNodeConnectionPool(new Uri(_elasticSearchConfigurationProvider.GetUri(type))),
															(builtin, settings) =>
																new JsonNetSerializer(builtin, settings, () => new JsonSerializerSettings
																{
																	NullValueHandling = NullValueHandling.Ignore,
																	DefaultValueHandling = DefaultValueHandling.Ignore,
																	DateFormatString = DateTimeFormats.ESDateFormatString
																},
																												resolver => resolver.NamingStrategy = new SnakeCaseNamingStrategy()
												))
												.DefaultIndex(_elasticSearchConfigurationProvider.GetAlias(type))
												.DisableDirectStreaming();

			return new ElasticClient(connectionSettings);
		}
	}
}
