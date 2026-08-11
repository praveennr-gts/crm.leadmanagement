using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Collections.Generic;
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

        public async Task<IEnumerable<CustomPage>> GetCustomPageAsync(int? pageId)
        {
            var result = await _agentWebsiteNavigationDAL.GetCustomPageAsync(_idAppUser, pageId);
            return Mapper.Map<IEnumerable<CustomPage>>(result);
        }

        public async Task<bool> SaveCustomPageAsync(CustomPage customPage)
        {
            var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
            return await _agentWebsiteNavigationDAL.SaveCustomPageAsync(_idAppUser, customPageInfo) > 0;
        }

        public async Task<bool> RemoveCustomPageAsync(int pageId)
            => await _agentWebsiteNavigationDAL.RemoveCustomPageAsync(_idAppUser, pageId) > 0;

        public async Task<string> GetCustomPageMetaAsync(int pageId)
            => await _agentWebsiteNavigationDAL.GetCustomPageMetaAsync(_idAppUser, pageId);

        public async Task<bool> SetCustomPageMetaAsync(int pageId, string meta)
            => await _agentWebsiteNavigationDAL.SetCustomPageMetaAsync(_idAppUser, pageId, meta) > 0;

        public async Task<CustomPage> SaveCustomPageWithResponseAsync(CustomPage customPage)
        {
            var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
            var result = await _agentWebsiteNavigationDAL.SaveCustomPageWithResponseAsync(_idAppUser, customPageInfo);
            return Mapper.Map<CustomPage>(result);
        }

        public async Task<IEnumerable<VendorPage>> GetVendorPagesAsync(int? idSource = null)
        {
            var result = await _agentWebsiteNavigationDAL.GetVendorPagesAsync(_idAppUser, idSource);
            return Mapper.Map<IEnumerable<VendorPage>>(result);
        }
    }
}
