using Elasticsearch.Net;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Nest;
using Nest.JsonNetSerializer;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Configuration;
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
			var alias = _elasticSearchConfigurationProvider.GetAlias(type);
			var uri = new Uri(_elasticSearchConfigurationProvider.GetUri(type));
			var connectionDetails = _elasticSearchConfigurationProvider.GetConnectionDetails(type);

			var isBWS = type == ElasticSearchType.Listings &&
						connectionDetails.IdWebsite >= Convert.ToInt32(ConfigurationManager.AppSettings["BWSwebsiteIdStartsFrom"]);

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
				.DefaultIndex(isBWS ? alias.Split(',').Select(i => i.Trim()).ToArray().First() : alias)
				.DisableDirectStreaming();

			return new ElasticClient(connectionSettings);
		}
	}
}
