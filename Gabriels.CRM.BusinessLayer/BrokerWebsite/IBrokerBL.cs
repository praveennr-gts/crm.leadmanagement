using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IBrokerBL
	{
		#region Broker's Website Design Studio - Settings - Domain Name tab

		Task<bool> GetBrokerWebsiteDomainStatusCheckAsync();

		Task<BrokerDomain> GetDomainNameAsync();

		Task<bool> SetDomainNameAsync(string domainName);


		Task<string> GetSslTicketStatusAsync();

		Task<bool> GetSslIsAddedStatusAsync();

		Task<bool> SetSslCertificateAsync(bool isSslAdded);

		#endregion Broker's Website Design Studio - Settings - Domain Name tab

		Task<IEnumerable<AdminUser>> GetAdminUsersAsync();

		Task<bool> AddAdminUserAsync(string name, string email, string profileImageUrl, bool active);

		Task<bool> UpdateAdminUserAsync(int idAppuser, string name, string email, string profileImageUrl, bool active);

		Task<bool> DeleteAdminUserAsync(int idAppuser);

		Task<bool> SaveBrokerWebsiteTrialPeriod();

		Task<TrialPeriod> GetBrokerWebsiteTrialPeriod();

		Task<bool> IsWebsiteLaunchedAsync();

		Task<SyncedToAffinity> MarkWebsiteLaunchedAsync();

		Task<object> GetLaunchInfoAsync();

		Task<bool> UpdateProfileAsync(string name, string email, string password, string profileRoundelImageUrl);

		Task<IEnumerable<Website>> GetActiveBrokerWebsitesAsync(string searchTerm);

		Task<bool> MarkBrokerageSettingsCompletedAsync(bool isBrokerageSettingsCompleted = false);

		Task<bool> GetBrokerageSettingsPageStatusAsync();

		Task<bool> SaveAddressAsync(string address, string city, string state, string zipcode, string brandingLogo);

		Task<string> GetTempAuthTokenForAgentLogin(string idAgent, string fName, string lName, string email);
	}
}
