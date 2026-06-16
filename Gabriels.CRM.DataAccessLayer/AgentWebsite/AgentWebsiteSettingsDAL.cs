using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
    public class AgentWebsiteSettingsDAL : BaseDataAccessLayer, IAgentWebsiteSettingsDAL
    {
        public AgentWebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
            IQueryStatsMessageProvider queryStatsMessageProvider)
            : base(sqlConfigurationProvider, queryStatsMessageProvider)
        {
        }

        public async Task<AgentWebsiteSeoInfo> GetSeoAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<AgentWebsiteSeoInfo>("usp_CRM_AgentWebsiteSettings_GetSEO", new
            {
                IdAppUser = idAppUser
            });

        public async Task<AgentWebsiteSeoInfo> GetDefaultSeoAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<AgentWebsiteSeoInfo>("usp_CRM_AgentWebsiteSettings_GetDefaultSEO", new
            {
                IdAppUser = idAppUser
            });

        public async Task<int> SetSeoAsync(int idAppUser, AgentWebsiteSeoInfo seo)
            => await ExecuteAsync("usp_CRM_AgentWebsiteSettings_SaveSEO", new
            {
                IdAppUser = idAppUser,
                seo.HomePagePMT,
                seo.HomePagePMD,
                seo.SearchResultsPagePMT,
                seo.SearchResultsPagePMD,
                seo.ListingDetailsPagePMT,
                seo.ListingDetailsPagePMD,
                seo.AgentProfilePagePMT,
                seo.AgentProfilePagePMD
            });
    }
}
