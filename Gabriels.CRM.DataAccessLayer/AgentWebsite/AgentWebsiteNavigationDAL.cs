using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
    public class AgentWebsiteNavigationDAL : BaseDataAccessLayer, IAgentWebsiteNavigationDAL
    {
        public AgentWebsiteNavigationDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<string> GetNavigationAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteNavigation_GetNavigation", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SaveNavigationAsync(int idAppUser, string currentPages)
            => await ExecuteAsync("usp_CRM_AgentWebsiteNavigation_SaveNavigation", new
            {
                IdAppUser = idAppUser,
                CurrentPages = currentPages
            });
    }
}
