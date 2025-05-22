using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
	public class StyleManagementDAL : BaseDataAccessLayer, IStyleManagementDAL
	{
		public StyleManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public StyleManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<string> GetStyleSectionAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_GetStyleSection", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetStyleSectionAsync(int idAppUser, string styleSection)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_SaveStyleSection", new
			{
				IdAppUser = idAppUser,
				StyleSectionJson = styleSection
			});
	}
}
