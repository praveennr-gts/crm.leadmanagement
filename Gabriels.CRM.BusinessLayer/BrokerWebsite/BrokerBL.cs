using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class BrokerBL : BaseBL, IBrokerBL
    {
        private readonly IBrokerDAL _brokerDAL;
        private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly Entities.Account.ApplicationUser _user;

        public BrokerBL(IBrokerDAL brokerDAL, IApplicationUserProvider applicationUserProvider)
        {
            _brokerDAL = brokerDAL;
            _applicationUserProvider = applicationUserProvider;
			_user = applicationUserProvider.GetApplicationUser();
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

        public async Task<bool> IsWebsiteLaunchedAsync()
			=> await _brokerDAL.IsWebsiteLaunchedAsync(_user.IdAppUser);

        public async Task<bool> MarkWebsiteLaunchedAsync()
			=> await _brokerDAL.MarkWebsiteLaunchedAsync(_user.IdAppUser) > 0;

        public async Task<object> GetLaunchInfoAsync()
			=> Mapper.Map<object>(await _brokerDAL.GetLaunchInfoAsync(_user.IdAppUser));
	}
}
