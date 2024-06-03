using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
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

		public async Task<AgentDomainInfo> GetDomainNameAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<AgentDomainInfo>("usp_CRM_AgentWebsite_GetDomain", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetDomainNameAsync(int idAppUser, string domainName, string subscriptionId,
			bool sslCertificateEnabled, bool isOwnDomain)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsite_SaveDomain", new
			{
				IdAppUser = idAppUser,
				DomainName = domainName,
				SSLCertificate = sslCertificateEnabled,
				IsYourDomain = isOwnDomain,
				SubscriptionId = subscriptionId
			});
		}

		public async Task<bool> GetAgentWebsiteDomainStatusCheckAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_GetDomainStatusCheck", new
			{
				IdAppUser = idAppUser
			});
		}       
    }
}