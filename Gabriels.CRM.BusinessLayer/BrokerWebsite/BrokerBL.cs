using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Net.Sockets;
using System.Threading.Tasks;
using Website = Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.Website;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class BrokerBL : BaseBL, IBrokerBL
	{
		private static string GenerateTemporaryPassword() => Guid.NewGuid().ToString("d").Substring(1, 7);

		private static async Task<bool> CheckSslCertificate(string domain)
		{
			try
			{
				using (var client = new TcpClient())
				{
					await client.ConnectAsync(domain, 443);
					using (var sslStream = new SslStream(client.GetStream(), false,
						       new RemoteCertificateValidationCallback(
							       (sender, certificate, chain, sslPolicyErrors) => true)))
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


		private readonly IMD5Hasher _md5Hasher;
		private readonly ApplicationUser _user;
		private readonly int _idAppUser;
		private readonly IAccountBL _accountBL;
		private readonly IBrokerDAL _brokerDAL;
		private readonly IBrokerProxyBL _brokerProxyBL;
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;


		public BrokerBL(IBrokerDAL brokerDAL, IApplicationUserProvider applicationUserProvider,
			IMD5Hasher md5Hasher, IAccountBL accountBL, IBrokerProxyBL brokerProxyBL, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			_md5Hasher = md5Hasher;
			_user = applicationUserProvider.GetApplicationUser();
			_idAppUser = _user.IdAppUser;
			_accountBL = accountBL;
			_brokerDAL = brokerDAL;
			_brokerProxyBL = brokerProxyBL;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
		}


		public async Task<bool> GetBrokerWebsiteDomainStatusCheckAsync()
			=> await _brokerDAL.GetBrokerWebsiteDomainStatusCheckAsync(_idAppUser);

		public async Task<BrokerDomain> GetDomainNameAsync()
			=> Mapper.Map<BrokerDomain>(await _brokerDAL.GetDomainNameAsync(_idAppUser));


		public async Task<bool> SetDomainNameAsync(string domainName, bool isOwnDomain)
		{
			var isSslEnabled = await CheckSslCertificate(domainName);
			return await _brokerDAL.SetDomainNameAsync(_idAppUser, domainName, isOwnDomain, isSslEnabled) > 0;
		}


		public async Task<string> GetSslTicketStatusAsync()
		{
			var status = (SSLTicketStatus)await _brokerDAL.GetSslTicketStatusAsync(_idAppUser);
			return status.GetEnumDescription();
		}

		public async Task<bool> GetSslIsAddedStatusAsync()
			=> await _brokerDAL.GetSslIsAddedStatusAsync(_idAppUser);

		public async Task<bool> SetSslCertificateAsync(bool isSslAdded)
			=> await _brokerDAL.SetSslCertificateAsync(_idAppUser, isSslAdded) > 0;


		public async Task<IEnumerable<AdminUser>> GetAdminUsersAsync()
			=> Mapper.Map<IEnumerable<AdminUser>>(await _brokerDAL.GetAdminUsersAsync(
				_user.CurrentContext.IdAccountGroup, _user.CurrentContext.IdAccount));

		public async Task<bool> AddAdminUserAsync(string name, string email, string profileImageUrl, bool active)
		{
			var tempPwd = GetHash(GenerateTemporaryPassword());
			var adminUserInfo = await _brokerDAL.AddAdminUserAsync(_user.CurrentContext.IdAccountGroup,
				_user.CurrentContext.IdAccount, name, email, profileImageUrl, active, tempPwd);
			if (adminUserInfo == null || adminUserInfo.IdAppUserContext <= 0)
			{
				return false;
			}

			var notificationData = new JSSerializer().Serialize(new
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


		public async Task<bool> UpdateAdminUserAsync(int idAppuser, string name, string email,
			string profileImageUrl, bool active)
			=> await _brokerDAL.UpdateAdminUserAsync(_user.CurrentContext.IdAccountGroup,
				_user.CurrentContext.IdAccount, idAppuser, name, email, profileImageUrl, active) > 0;

		public async Task<bool> DeleteAdminUserAsync(int idAppuser)
			=> await _brokerDAL.DeleteAdminUserAsync(_user.CurrentContext.IdAccountGroup,
				_user.CurrentContext.IdAccount, idAppuser) > 0;


		public async Task<bool> SaveBrokerWebsiteTrialPeriod()
			=> await _brokerDAL.SaveBrokerWebsiteTrialPeriod(_idAppUser) > 0;

		public async Task<TrialPeriod> GetBrokerWebsiteTrialPeriod()
			=> Mapper.Map<TrialPeriod>(await _brokerDAL.GetBrokerWebsiteTrialPeriod(_idAppUser));


		public async Task<bool> IsWebsiteLaunchedAsync()
			=> await _brokerDAL.IsWebsiteLaunchedAsync(_idAppUser);

		public async Task<bool> MarkWebsiteLaunchedAsync()
			=> await _brokerDAL.MarkWebsiteLaunchedAsync(_idAppUser) > 0;

		public async Task<object> GetLaunchInfoAsync()
			=> Mapper.Map<object>(await _brokerDAL.GetLaunchInfoAsync(_idAppUser));


		public async Task<bool> UpdateProfileAsync(string name, string email, string password,
			string profileRoundelImageUrl)
			=> await _brokerDAL.UpdateProfileAsync(_user.CurrentContext.IdAppUser, name, email,
				string.IsNullOrEmpty(password) ? null : GetHash(password), profileRoundelImageUrl) > 0;


		public async Task<bool> MlsApprovalNotificationAsync(string mlsName, bool isNewMls)
			=> await _brokerDAL.MlsApprovalNotificationAsync(_user.CurrentContext.IdAppUserContext,
				mlsName, isNewMls) > 0;

		public async Task<IEnumerable<Website>> GetActiveBrokerWebsitesAsync(string searchTerm)
			=> Mapper.Map<IEnumerable<Website>>(await _brokerDAL.GetActiveBrokerWebsitesAsync(searchTerm));

		public async Task<bool> MarkBrokerageSettingsCompletedAsync(bool isBrokerageSettingsCompleted = false)
			=> await _brokerDAL.MarkBrokerageSettingsCompletedAsync(_idAppUser, isBrokerageSettingsCompleted) > 0;

		public async Task<bool> GetBrokerageSettingsPageStatusAsync()
			=> await _brokerDAL.GetBrokerageSettingsPageStatusAsync(_idAppUser);

		public async Task<bool> SaveAddressAsync(string address, string city, string state, string zipcode)
			=> await _brokerDAL.SaveAddressAsync(_user.Website.IdWebsite, address, city, state, zipcode) > 0;


		/// <summary>
		/// before Adding MLS, double-check Admin API if (idWebsite, idMLS) return an approved MLS
		/// and add MLS only if that's true
		/// </summary>
		/// <param name="adminAPIUrl"></param>
		/// <param name="idWebsite"></param>
		/// <param name="idMls"></param>
		/// <returns></returns>
		public async Task<bool> AddMlsToWebsiteAsync(string adminAPIUrl, int idWebsite, int idMls)
		{
			var success = await IsMlsApproved(adminAPIUrl, idWebsite, idMls) &&
				await _brokerDAL.SaveMlsToWebsiteAsync(idWebsite, idMls) > 0;

			if (success) _elasticSearchConfigurationProvider.ClearCache();

			return success;
		}   

		/// <summary>
		/// only if isActive == true, double-check Admin API if (idWebsite, idMLS) return an approved MLS
		/// and only if that's true also, save MLS
		/// </summary>
		/// <param name="adminAPIUrl"></param>
		/// <param name="idMls"></param>
		/// <param name="isActive"></param>
		/// <returns></returns>
		public async Task<bool> SetMlsActiveStatusAsync(string adminAPIUrl, int idMls, bool isActive)
			=> isActive &&
			   await IsMlsApproved(adminAPIUrl, _user.Website.IdWebsite, idMls) &&
			   await _brokerDAL.SaveMlsToWebsiteAsync(_user.Website.IdWebsite, idMls) > 0;


		/// <summary>
		/// Check Admin API if (idWebsite, idMLS) return an approved MLS
		/// </summary>
		/// <param name="adminAPIUrl"></param>
		/// <param name="idWebsite"></param>
		/// <param name="idMls"></param>
		/// <returns></returns>
		/// <exception cref="NotImplementedException"></exception>
		public async Task<bool> IsMlsApproved(string adminAPIUrl, int idWebsite, int idMls)
			=> string.Equals(await _brokerProxyBL.GetMlsApprovalStatusAsync(adminAPIUrl, idWebsite, idMls),
				"Approved", StringComparison.InvariantCultureIgnoreCase);

		private string GetHash(string initialValue) => _md5Hasher.GetHash(initialValue);
	}
}
