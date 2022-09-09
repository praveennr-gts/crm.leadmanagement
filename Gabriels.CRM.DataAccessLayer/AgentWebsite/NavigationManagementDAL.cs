using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class NavigationManagementDAL : BaseDataAccessLayer, INavigationManagementDAL
	{
		public NavigationManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public NavigationManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<string> GetNavigation(int idAppUser)
		{

			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteNavigation_GetNavigationByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SaveNavigation(int idAppUser, string currentPages)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteNavigation_SaveNavigationByIdAppUser", new
			{
				IdAppUser = idAppUser,
				CurrentPages = currentPages
			});
		}
	}
}
