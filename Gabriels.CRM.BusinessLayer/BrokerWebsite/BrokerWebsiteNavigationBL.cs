using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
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
    }
}
