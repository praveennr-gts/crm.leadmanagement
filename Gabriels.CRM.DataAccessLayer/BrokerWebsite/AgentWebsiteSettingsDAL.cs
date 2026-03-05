using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
	public class AgentWebsiteSettingsDAL : BaseDataAccessLayer, IAgentWebsiteSettingsDAL
	{
		public AgentWebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		
		public async Task<string> GetDefaultPayloadAsync()
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_AgentWebsiteDefaultPayloadToAffinity");

		public async Task<int> ActivateAsync(int idWebsite, string idAgent, bool isTeam)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_AgentWebsiteActivation", new
			{
				IdWebsite = idWebsite,
				IdAgent = idAgent,
				IsTeam= isTeam
			});

		public async Task<int> DeActivateAsync(int idWebsite, string idAgent)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_AgentWebsiteDeActivation", new
			{
				IdWebsite = idWebsite,
				IdAgent = idAgent
			});

        public async Task<AgentWebsitePlanDataInfo> GetAgentWebsitePlanByIdAgentAsync(string idAgent)
            => await QueryFirstOrDefaultAsync<AgentWebsitePlanDataInfo>("usp_CRM_AgentWebsite_GetPlanByIdAgent", new
            {                
                IdAgent = idAgent
            });
    }
}
