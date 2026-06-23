using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
	public interface IBrokerDAL
	{
		#region Broker's Website Design Studio - Settings - Domain Name tab

		Task<bool> GetBrokerWebsiteDomainStatusCheckAsync(int idAppUser);

		Task<BrokerDomainInfo> GetDomainNameAsync(int idAppUser);

		Task<int> SetDomainNameAsync(int idAppUser, string domainName);


		Task<int> GetSslTicketStatusAsync(int idAppUser);

		Task<bool> GetSslIsAddedStatusAsync(int idAppUser);

		Task<int> SetSslCertificateAsync(int idAppUser, bool isSslAdded);

		#endregion Broker's Website Design Studio - Settings - Domain Name tab

		Task<IEnumerable<AdminUserInfo>> GetAdminUsersAsync(int idAccountGroup, int idAccount);

		Task<AdminUserInfo> AddAdminUserAsync(int idAccountGroup, int idAccount,
			string name, string email, string profileImageUrl, bool active, string password);

		Task<int> UpdateAdminUserAsync(int idAccountGroup, int idAccount, int idAppUser,
			string name, string email, string profileImageUrl, bool active);

		Task<int> DeleteAdminUserAsync(int idAccountGroup, int idAccount, int idAppUser);


		Task<int> SaveBrokerWebsiteTrialPeriod(int idAppUser);

		Task<TrialPeriodInfo> GetBrokerWebsiteTrialPeriod(int idAppUser);

		Task<bool> IsWebsiteLaunchedAsync(int idAppUser);

		Task<SyncedToAffinityInfo> MarkWebsiteLaunchedAsync(int idAppUser);

		Task<object> GetLaunchInfoAsync(int idAppUser);


		Task<int> UpdateProfileAsync(int idAppUser, string name, string email, string password,
			string profileRoundelImageUrl);


		Task<int> MlsApprovalNotificationAsync(int idAppUserContext, string mlsName, bool isNewMls);

		Task<IEnumerable<WebsiteInfo>> GetActiveBrokerWebsitesAsync(string searchTerm);

		Task<int> MarkBrokerageSettingsCompletedAsync(int idAppUser, bool isBrokerageSettingsCompleted = false);

		Task<bool> GetBrokerageSettingsPageStatusAsync(int idAppUser);

		Task<int> SaveAddressAsync(int idWebsite, string address, string city, string state, string zipcode, string brandingLogo);


		Task<int> SaveMlsToWebsiteAsync(int idWebsite, int idMls, bool isActive = true);

		Task<string> GetTempAuthTokenForAgentLogin(int idWebsite, string idAgent, string fName, string lName, string email);
	}
}
