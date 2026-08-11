using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class BrokerWebsiteNavigationBL : BaseBL, IBrokerWebsiteNavigationBL
    {
        private readonly IBrokerWebsiteNavigationDAL _brokerWebsiteNavigationDAL;
        private readonly int _idAppUser;

        public BrokerWebsiteNavigationBL(IBrokerWebsiteNavigationDAL brokerWebsiteNavigationDAL,
            IApplicationUserProvider applicationUserProvider)
        {
            _brokerWebsiteNavigationDAL = brokerWebsiteNavigationDAL;
            _idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
        }

        public async Task<string> GetNavigationAsync()
            => await _brokerWebsiteNavigationDAL.GetNavigationAsync(_idAppUser);

        public async Task<bool> SaveNavigationAsync(string currentPages)
            => await _brokerWebsiteNavigationDAL.SaveNavigationAsync(_idAppUser, currentPages) > 0;

        public async Task<IEnumerable<CustomPage>> GetCustomPageAsync(int? pageId)
        {
            var result = await _brokerWebsiteNavigationDAL.GetCustomPageAsync(_idAppUser, pageId);
            return Mapper.Map<IEnumerable<CustomPage>>(result);
        }

        public async Task<bool> SaveCustomPageAsync(CustomPage customPage)
        {
            var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
            return await _brokerWebsiteNavigationDAL.SaveCustomPageAsync(_idAppUser, customPageInfo) > 0;
        }

        public async Task<bool> RemoveCustomPageAsync(int pageId)
            => await _brokerWebsiteNavigationDAL.RemoveCustomPageAsync(_idAppUser, pageId) > 0;

        public async Task<string> GetCustomPageMetaAsync(int pageId)
            => await _brokerWebsiteNavigationDAL.GetCustomPageMetaAsync(_idAppUser, pageId);

        public async Task<bool> SetCustomPageMetaAsync(int pageId, string meta)
            => await _brokerWebsiteNavigationDAL.SetCustomPageMetaAsync(_idAppUser, pageId, meta) > 0;

        public async Task<CustomPage> SaveCustomPageWithResponseAsync(CustomPage customPage)
        {
            var customPageInfo = Mapper.Map<CustomPageInfo>(customPage);
            var result = await _brokerWebsiteNavigationDAL.SaveCustomPageWithResponseAsync(_idAppUser, customPageInfo);
            return Mapper.Map<CustomPage>(result);
        }

        public async Task<IEnumerable<VendorPage>> GetVendorPagesAsync(int? idSource = null)
        {
            var result = await _brokerWebsiteNavigationDAL.GetVendorPagesAsync(_idAppUser, idSource);
            return Mapper.Map<IEnumerable<VendorPage>>(result);
        }
    }
}
