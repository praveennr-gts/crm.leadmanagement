using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class BrokerBL : BaseBL, IBrokerBL
    {
        private readonly IMD5Hasher _md5Hasher;
        private readonly IBrokerDAL _brokerDAL;
        private readonly IApplicationUserProvider _applicationUserProvider;

        public BrokerBL(IBrokerDAL brokerDAL, IApplicationUserProvider applicationUserProvider, IMD5Hasher md5Hasher)
        {
            _brokerDAL = brokerDAL;
            _applicationUserProvider = applicationUserProvider;
            _md5Hasher = md5Hasher;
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

        public async Task<IEnumerable<AdminUser>> GetAdminUsersAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return Mapper.Map<IEnumerable<AdminUser>>(await _brokerDAL.GetAdminUsersAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount));
        }

        public async Task<bool> AddAdminUserAsync(string name, string email, string profileImageUrl, bool active)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _brokerDAL.AddAdminUserAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount, name, email, profileImageUrl, active) > 0;
        }

        public async Task<bool> UpdateAdminUserAsync(int idAppuser, string name, string email, string profileImageUrl, bool active)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _brokerDAL.UpdateAdminUserAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount, idAppuser, name, email, profileImageUrl, active) > 0;
        }

        public async Task<bool> DeleteAdminUserAsync(int idAppuser)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _brokerDAL.DeleteAdminUserAsync(user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAccount, idAppuser) > 0;
        }

        public async Task<bool> SaveBrokerWebsiteTrialPeriod()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _brokerDAL.SaveBrokerWebsiteTrialPeriod(user.IdAppUser) > 0;
		}

        public async Task<TrialPeriod> GetBrokerWebsiteTrialPeriod()
        {
	        var user = _applicationUserProvider.GetApplicationUser();
	        var result = await _brokerDAL.GetBrokerWebsiteTrialPeriod(user.IdAppUser);
	        return Mapper.Map<TrialPeriod>(result);
        }

        public async Task<bool> UpdateProfileAsync(string name, string email, string password, string profileRoundelImageUrl)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _brokerDAL.UpdateProfileAsync(user.CurrentContext.IdAppUser, name, email, string.IsNullOrEmpty(password) ? null : _md5Hasher.GetHash(password), profileRoundelImageUrl) > 0;
        }
    }
}
