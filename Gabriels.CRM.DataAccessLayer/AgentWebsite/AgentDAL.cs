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

		public async Task<DomainInfo> GetDomainNameAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_GetDomain"
				: "usp_CRM_BrokerWebsite_GetDomain";
			return await QueryFirstOrDefaultAsync<DomainInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetDomainNameAsync(int idAppUser, string domainName, string subscriptionId,
			bool sslCertificateEnabled, bool isOwnDomain, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_SaveDomain"
				: "usp_CRM_BrokerWebsite_SaveDomain";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				DomainName = domainName,
				SSLCertificate = sslCertificateEnabled,
				IsYourDomain = isOwnDomain,
				SubscriptionId = subscriptionId
			});
		}

		public async Task<bool> GetAgentWebsiteDomainStatusCheck(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_GetDomainStatusCheck"
				: "usp_CRM_BrokerWebsite_GetDomainStatusCheck";
			return await QueryFirstOrDefaultAsync<bool>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

        public async Task<BrokerWebsiteDomainInfo> GetBrokerWebsiteDomainNameAsync(int idAppUser)
        {
            return await QueryFirstOrDefaultAsync<BrokerWebsiteDomainInfo>("usp_CRM_BrokerWebsite_GetDomain", new
            {
                IdAppUser = idAppUser
            });
        }

        public async Task<int> SetBrokerWebsiteDomainNameAsync(int idAppUser, string domainName, string sslCertificateFileName, string sslCertificateFilePath)
        {
            return await ExecuteAsync("usp_CRM_BrokerWebsite_SaveDomain", new
            {
                IdAppUser = idAppUser,
                DomainName = domainName,
                SSLCertificateFileName = sslCertificateFileName,
                SSLCertificateFilePath = sslCertificateFilePath
            });
        }
    }
}