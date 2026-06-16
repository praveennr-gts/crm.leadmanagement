using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public class AgentWebsiteSettingsBL : BaseBL, IAgentWebsiteSettingsBL
    {
        private readonly IAgentWebsiteSettingsDAL _agentWebsiteSettingsDAL;
        private readonly int _idAppUser;

        public AgentWebsiteSettingsBL(IAgentWebsiteSettingsDAL agentWebsiteSettingsDAL,
            IApplicationUserProvider applicationUserProvider)
        {
            _agentWebsiteSettingsDAL = agentWebsiteSettingsDAL;
            _idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
        }

        public async Task<AgentWebsiteSeo> GetSeoAsync(bool isDefault = false)
            => isDefault
                ? Mapper.Map<AgentWebsiteSeo>(await _agentWebsiteSettingsDAL.GetDefaultSeoAsync(_idAppUser))
                : Mapper.Map<AgentWebsiteSeo>(await _agentWebsiteSettingsDAL.GetSeoAsync(_idAppUser));

        public async Task<bool> SetSeoAsync(AgentWebsiteSeo seo)
            => await _agentWebsiteSettingsDAL.SetSeoAsync(_idAppUser, Mapper.Map<AgentWebsiteSeoInfo>(seo)) > 0;
    }
}
