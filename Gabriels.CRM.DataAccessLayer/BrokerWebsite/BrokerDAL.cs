using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
	public class BrokerDAL : BaseDataAccessLayer, IBrokerDAL
	{
		public BrokerDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		#region Broker's Website Design Studio - Settings - Domain Name tab

		public async Task<bool> GetBrokerWebsiteDomainStatusCheckAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_GetDomainStatusCheck", new
			{
				IdAppUser = idAppUser
			});

		public async Task<BrokerDomainInfo> GetDomainNameAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<BrokerDomainInfo>("usp_CRM_BrokerWebsite_GetDomain", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetDomainNameAsync(int idAppUser, string domainName)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_SaveDomain", new
			{
				IdAppUser = idAppUser,
				DomainName = domainName
			});


		public async Task<int> GetSslTicketStatusAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_BrokerWebsite_GetSSLCertificateTicketStatus", new
			{
				IdAppUser = idAppUser
			});

		public async Task<bool> GetSslIsAddedStatusAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_GetSSLCertificateIsAdded", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetSslCertificateAsync(int idAppUser, bool isSslAdded)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_SaveSSLCertificate", new
			{
				IdAppUser = idAppUser,
				IsSslAdded = isSslAdded
			});

		#endregion Broker's Website Design Studio - Settings - Domain Name tab

		public async Task<IEnumerable<AdminUserInfo>> GetAdminUsersAsync(int idAccountGroup, int idAccount)
			=> await QueryAsync<AdminUserInfo>("usp_CRM_BrokerWebsite_GetAdminUser", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount
			});

		public async Task<AdminUserInfo> AddAdminUserAsync(int idAccountGroup, int idAccount,
			string name, string email, string profileImageUrl, bool active, string password)
			=> await QueryFirstOrDefaultAsync<AdminUserInfo>("usp_CRM_BrokerWebsite_AddAdminUser", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				Name = name,
				Email = email,
				ProfileImageUrl = profileImageUrl,
				Active = active,
				Password = password
			});

		public async Task<int> UpdateAdminUserAsync(int idAccountGroup, int idAccount, int idAppUser,
			string name, string email, string profileImageUrl, bool active)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_UpdateAdminUser", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				IdAppUser = idAppUser,
				Name = name,
				Email = email,
				ProfileImageUrl = profileImageUrl,
				Active = active
			});

		public async Task<int> DeleteAdminUserAsync(int idAccountGroup, int idAccount, int idAppUser)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_DeleteAdminUser", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				IdAppUser = idAppUser
			});


		public async Task<int> SaveBrokerWebsiteTrialPeriod(int idAppUser)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_SaveTrialPeriodByIdAppUser", new
			{
				IdAppUser = idAppUser
			});

		public async Task<TrialPeriodInfo> GetBrokerWebsiteTrialPeriod(int idAppUser)
			=> await QueryFirstOrDefaultAsync<TrialPeriodInfo>("usp_CRM_BrokerWebsite_GetTrialPeriod", new
			{
				IdAppUser = idAppUser
			});

		public async Task<bool> IsWebsiteLaunchedAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_IsWebsiteLaunched", new
			{
				IdAppUser = idAppUser
			});

		public async Task<SyncedToAffinityInfo> MarkWebsiteLaunchedAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<SyncedToAffinityInfo>("usp_CRM_BrokerWebsite_MarkWebsiteLaunched", 1200, new
			{
				IdAppUser = idAppUser
			});

		public async Task<object> GetLaunchInfoAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_GetLaunchInfo", new
			{
				IdAppUser = idAppUser
			});


		public async Task<int> UpdateProfileAsync(int idAppUser, string name, string email, string password,
			string profileRoundelImageUrl) => await ExecuteAsync("usp_CRM_BrokerWebsite_UpdateProfile", new
		{
			IdAppUser = idAppUser,
			Name = name,
			Email = email,
			Password = password,
			ProfileRoundelImageUrl = profileRoundelImageUrl
		});


		public async Task<int> MlsApprovalNotificationAsync(int idAppUserContext, string mlsName, bool isNewMls)
			=> await ExecuteAsync("usp_CRM_ProcessVelocityMLSApprovalNotification", new
			{
				IdAppUserContext = idAppUserContext,
				MLSName = mlsName,
				IsNewMLS = isNewMls
			});

		public async Task<IEnumerable<WebsiteInfo>> GetActiveBrokerWebsitesAsync(string searchTerm)
			=> await QueryAsync<WebsiteInfo>("usp_CRM_GetActiveBrokerWebsitesBySearchTerm", new
			{
				SearchTerm = searchTerm
			});

		public async Task<int> MarkBrokerageSettingsCompletedAsync(int idAppUser,
			bool isBrokerageSettingsCompleted = false)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_MarkBrokerageSettingsCompleted", new
			{
				IdAppUser = idAppUser,
				IsBrokerageSettingsCompleted = isBrokerageSettingsCompleted
			});

		public async Task<bool> GetBrokerageSettingsPageStatusAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_GetBrokerageSettingsPageStatus", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SaveAddressAsync(int idWebsite, string address, string city,
			string state, string zipcode, string brandingLogo)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSettings_SaveAddress", new
			{
				IdWebsite = idWebsite,
				Address = address,
				City = city,
				State = state,
				Zipcode = zipcode,
                BrandingLogo = brandingLogo
            });


		public async Task<int> SaveMlsToWebsiteAsync(int idWebsite, int idMls, bool isActive = true)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_SaveMLS", new
			{
				IdWebsite = idWebsite,
				IdMLS = idMls,
				IsActive = isActive
			});

		public async Task<string> GetTempAuthTokenForAgentLogin(int idWebsite, string idAgent, string fName, string lName, string email)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_CreateAgentAccount", new
			{
				Email = email,
				FirstName = fName,
				LastName = lName,
				IdAgent = idAgent,
				IdWebsite = idWebsite
			});
	}
}
