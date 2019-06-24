using Gabriels.CRM.DataAccessLayer.Base.Contracts;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer : ISqlDataAccessLayer, IEndecaDataAccessLayer, IElasticSearchDataAccessLayer
	{
		protected readonly ISqlConfigurationProvider SqlConfigurationProvider;

		protected IElasticSearchClientProvider ElasticSearchClientProvider;
		
		protected readonly IElasticSearchConfigurationProvider ElasticSearchConfigurationProvider;

		protected readonly IQueryStatsMessageProvider QueryStatsMessageProvider;

		protected BaseDataAccessLayer(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
		{
			SqlConfigurationProvider = sqlConfigurationProvider;
			QueryStatsMessageProvider = queryStatsMessageProvider;
		}

		protected BaseDataAccessLayer(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			SqlConfigurationProvider = sqlConfigurationProvider;
			QueryStatsMessageProvider = queryStatsMessageProvider;
			ElasticSearchClientProvider = elasticSearchClientProvider;
			ElasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
		}
	}
}
