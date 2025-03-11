using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class BrokerBL : BaseBL, IBrokerBL
	{
		private readonly IMD5Hasher _md5Hasher;
		private readonly IBrokerDAL _brokerDAL;
		private readonly Entities.Account.ApplicationUser _user;
		private readonly IAccountBL _accountBL;

        public BrokerBL(IBrokerDAL brokerDAL, IApplicationUserProvider applicationUserProvider, IMD5Hasher md5Hasher, IAccountBL accountBL)
		{
			_md5Hasher = md5Hasher;
			_brokerDAL = brokerDAL;
			_user = applicationUserProvider.GetApplicationUser();
			_accountBL = accountBL;
        }

		public async Task<BrokerDomain> GetDomainNameAsync()
			=> Mapper.Map<BrokerDomain>(await _brokerDAL.GetDomainNameAsync(_user.IdAppUser));

		private async Task<bool> CheckSslCertificate(string domain)
		{
			try
			{
				using (TcpClient client = new TcpClient())
				{
					await client.ConnectAsync(domain, 443);
					using (SslStream sslStream = new SslStream(client.GetStream(), false,
						new RemoteCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true)))
					{
						await sslStream.AuthenticateAsClientAsync(domain);
						return sslStream.RemoteCertificate != null;
					}
				}
			}
			catch
			{
				return false;
			}
		}

		public async Task<bool> SetDomainNameAsync(string domainName, string sslCertificateFileName,
			string sslCertificateFilePath)
			=> await _brokerDAL.SetDomainNameAsync(_user.IdAppUser, domainName, await CheckSslCertificate(domainName), sslCertificateFileName,
				sslCertificateFilePath) > 0;

		public async Task<bool> GetBrokerWebsiteDomainStatusCheckAsync()
			=> await _brokerDAL.GetBrokerWebsiteDomainStatusCheckAsync(_user.IdAppUser);

		public async Task<IEnumerable<AdminUser>> GetAdminUsersAsync()
			=> Mapper.Map<IEnumerable<AdminUser>>(await _brokerDAL.GetAdminUsersAsync(
				_user.CurrentContext.IdAccountGroup, _user.CurrentContext.IdAccount));

		public async Task<bool> AddAdminUserAsync(string name, string email, string profileImageUrl, bool active)
		{
            var tempPwd = Guid.NewGuid().ToString("d").Substring(1, 7);
			var adminUserInfo = await _brokerDAL.AddAdminUserAsync(_user.CurrentContext.IdAccountGroup, _user.CurrentContext.IdAccount,
				name, email, profileImageUrl, active, _md5Hasher.GetHash(tempPwd));
            if (adminUserInfo != null && adminUserInfo.IdAppUserContext > 0)
			{
                var notificationData = new JSSerializer().Serialize( new
				{ 
					Message = new 
					{
						Name = name,
						Email = email,
						Password = tempPwd,
						MasterUserName = _user.AppUserName,
						CompanyName = _user.BrokerName,
						HostName = adminUserInfo.WebsiteUrl
					} 
				});

                return await _accountBL.AddEmailNotificationAsync(adminUserInfo.IdAppUserContext, 
					(int)NotificationType.BrokerAddAdminUserNotification, notificationData);
            }                
            return false;
		}

		public async Task<bool> UpdateAdminUserAsync(int idAppuser, string name, string email, string profileImageUrl,
			bool active)
			=> await _brokerDAL.UpdateAdminUserAsync(_user.CurrentContext.IdAccountGroup,
				_user.CurrentContext.IdAccount, idAppuser, name, email, profileImageUrl, active) > 0;

		public async Task<bool> DeleteAdminUserAsync(int idAppuser)
			=> await _brokerDAL.DeleteAdminUserAsync(_user.CurrentContext.IdAccountGroup,
				_user.CurrentContext.IdAccount, idAppuser) > 0;

		public async Task<bool> SaveBrokerWebsiteTrialPeriod()
			=> await _brokerDAL.SaveBrokerWebsiteTrialPeriod(_user.IdAppUser) > 0;

		public async Task<TrialPeriod> GetBrokerWebsiteTrialPeriod()
			=> Mapper.Map<TrialPeriod>(await _brokerDAL.GetBrokerWebsiteTrialPeriod(_user.IdAppUser));

		public async Task<bool> IsWebsiteLaunchedAsync()
			=> await _brokerDAL.IsWebsiteLaunchedAsync(_user.IdAppUser);

		public async Task<bool> MarkWebsiteLaunchedAsync()
			=> await _brokerDAL.MarkWebsiteLaunchedAsync(_user.IdAppUser) > 0;

		public async Task<object> GetLaunchInfoAsync()
			=> Mapper.Map<object>(await _brokerDAL.GetLaunchInfoAsync(_user.IdAppUser));

		public async Task<bool> UpdateProfileAsync(string name, string email, string password,
			string profileRoundelImageUrl)
			=> await _brokerDAL.UpdateProfileAsync(_user.CurrentContext.IdAppUser, name, email,
				string.IsNullOrEmpty(password) ? null : _md5Hasher.GetHash(password), profileRoundelImageUrl) > 0;

		public async Task<bool> MlsApprovalNotificationAsync(string mlsName)
			=> await _brokerDAL.MlsApprovalNotificationAsync(_user.CurrentContext.IdAppUserContext, mlsName) > 0;

		public async Task<IEnumerable<Website>> GetActiveBrokerWebsitesAsync(string searchTerm)
			=> Mapper.Map<IEnumerable<Website>>(await _brokerDAL.GetActiveBrokerWebsitesAsync(searchTerm));        
    }
}
