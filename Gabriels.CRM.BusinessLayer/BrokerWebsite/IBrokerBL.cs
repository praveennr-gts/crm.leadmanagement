using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IBrokerBL
	{
		Task<bool> GetBrokerWebsiteDomainStatusCheckAsync();

		Task<BrokerDomain> GetDomainNameAsync();

		Task<bool> SetDomainNameAsync(string domainName, bool isOwnDomain);


		Task<string> GetSslTicketStatusAsync();

		Task<bool> GetSslIsAddedStatusAsync();

		Task<bool> SetSslCertificateAsync(bool isSslAdded);


		Task<IEnumerable<AdminUser>> GetAdminUsersAsync();

		Task<bool> AddAdminUserAsync(string name, string email, string profileImageUrl, bool active);

		Task<bool> UpdateAdminUserAsync(int idAppuser, string name, string email, string profileImageUrl, bool active);

		Task<bool> DeleteAdminUserAsync(int idAppuser);


		Task<bool> SaveBrokerWebsiteTrialPeriod();

		Task<TrialPeriod> GetBrokerWebsiteTrialPeriod();


		Task<bool> IsWebsiteLaunchedAsync();

		Task<bool> MarkWebsiteLaunchedAsync();

		Task<object> GetLaunchInfoAsync();


		Task<bool> UpdateProfileAsync(string name, string email, string password, string profileRoundelImageUrl);


		Task<bool> MlsApprovalNotificationAsync(string mlsName, bool isNewMls);

		Task<IEnumerable<Website>> GetActiveBrokerWebsitesAsync(string searchTerm);

		Task<bool> MarkBrokerageSettingsCompletedAsync(bool isBrokerageSettingsCompleted = false);

		Task<bool> GetBrokerageSettingsPageStatusAsync();

		Task<bool> SaveAddressAsync(string address, string city, string state, string zipcode);


		Task<bool> AddMlsToWebsiteAsync(string adminAPIUrl, int idWebsite, int idMls);

		Task<bool> SetMlsActiveStatusAsync(string adminAPIUrl, int idMLS, bool isActive);

		Task<bool> IsMlsApproved(string adminAPIUrl, int idWebsite, int idMls);
	}
}
