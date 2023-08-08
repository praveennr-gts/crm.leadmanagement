using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
    public class AgentWebsiteManagementDAL : BaseDataAccessLayer, IAgentWebsiteManagementDAL
	{
		public AgentWebsiteManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public AgentWebsiteManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_HasWebsiteChangedSincePublish", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<bool> IsPaymentCompleted(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_IsPaymentCompleted", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<SyncedToAffinityInfo> MarkWebsiteToBeSyncedToAffinity(int idAppUser)
		{
            return await QueryFirstOrDefaultAsync<SyncedToAffinityInfo>("usp_CRM_AgentWebsite_MarkWebsiteToBeSyncedToAffinity", 40, new
            {
                IdAppUser = idAppUser
            });   
        }

		public async Task<DateTime?> GetLastPublishDate(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<DateTime?>("usp_CRM_AgentWebsite_GetLastPublishDate", new
            {
                IdAppUser = idAppUser
            });
        }        
    }
}
