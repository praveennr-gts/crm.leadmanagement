using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public class AgentWebsiteNavigationBL : BaseBL, IAgentWebsiteNavigationBL
    {
        private readonly IAgentWebsiteNavigationDAL _agentWebsiteNavigationDAL;
        private readonly int _idAppUser;

        public AgentWebsiteNavigationBL(IAgentWebsiteNavigationDAL agentWebsiteNavigationDAL,
            IApplicationUserProvider applicationUserProvider)
        {
            _agentWebsiteNavigationDAL = agentWebsiteNavigationDAL;
            _idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
        }

        public async Task<string> GetNavigationAsync()
            => await _agentWebsiteNavigationDAL.GetNavigationAsync(_idAppUser);

        public async Task<bool> SaveNavigationAsync(string currentPages)
            => await _agentWebsiteNavigationDAL.SaveNavigationAsync(_idAppUser, currentPages) > 0;
    }
}
