using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class BrokerBL : BaseBL, IBrokerBL
    {
        private readonly IBrokerDAL _brokerDAL;
        private readonly IApplicationUserProvider _applicationUserProvider;

        public BrokerBL(IBrokerDAL brokerDAL, IApplicationUserProvider applicationUserProvider)
        {
            _brokerDAL = brokerDAL;
            _applicationUserProvider = applicationUserProvider;
        }

        public async Task<BrokerDomain> GetDomainNameAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return Mapper.Map<BrokerDomain>(await _brokerDAL.GetDomainNameAsync(user.IdAppUser));
        }

        public async Task<bool> SetDomainNameAsync(string domainName, string sslCertificateFileName, string sslCertificateFilePath)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _brokerDAL.SetDomainNameAsync(user.IdAppUser, domainName, sslCertificateFileName, sslCertificateFilePath) > 0;
        }

        public async Task<bool> GetBrokerWebsiteDomainStatusCheckAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _brokerDAL.GetBrokerWebsiteDomainStatusCheckAsync(user.IdAppUser);
        }
    }
}
