using Gabriels.CRM.DataAccessLayer.Base.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer : ISqlDataAccessLayer, IEndecaDataAccessLayer, IElasticSearchAccessLayer
	{
		protected readonly ISqlConfigurationProvider SqlConfigurationProvider;

		protected readonly IQueryStatsMessageProvider QueryStatsMessageProvider;

		protected BaseDataAccessLayer(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
		{
			SqlConfigurationProvider = sqlConfigurationProvider;
			QueryStatsMessageProvider = queryStatsMessageProvider;
		}
	}
}
