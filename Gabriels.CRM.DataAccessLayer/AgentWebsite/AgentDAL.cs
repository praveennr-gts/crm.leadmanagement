using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class AgentDAL : BaseDataAccessLayer, IAgentDAL
	{
		public AgentDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public AgentDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<string> GetDomainNameAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsite_GetDomain", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<bool> SetDomainNameAsync(int idAppUser, string domainName)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_SaveDomain", new
			{
				IdAppUser = idAppUser,
				DomainName = domainName
			});
		}

	}
}
