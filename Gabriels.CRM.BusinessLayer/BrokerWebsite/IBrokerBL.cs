using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IBrokerBL
	{
		Task<bool> GetBrokerWebsiteDomainStatusCheckAsync();

		Task<BrokerDomain> GetDomainNameAsync();

		Task<bool> SetDomainNameAsync(string domainName, string sslCertificateFileName, string sslCertificateFilePath);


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


		Task<bool> MlsApprovalNotificationAsync(string mlsName);

		Task<IEnumerable<Website>> GetActiveBrokerWebsitesAsync(string searchTerm);
	}
}
