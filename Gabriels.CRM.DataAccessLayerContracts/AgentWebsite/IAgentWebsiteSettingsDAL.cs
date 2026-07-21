using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IAgentWebsiteSettingsDAL
    {
        Task<AgentWebsiteSeoInfo> GetSeoAsync(int idAppUser);

        Task<AgentWebsiteSeoInfo> GetDefaultSeoAsync(int idAppUser);

        Task<int> SetSeoAsync(int idAppUser, AgentWebsiteSeoInfo seo);

        Task<string> GetGoogleAnalyticsAsync(int idAppUser);

        Task<int> SetGoogleAnalyticsAsync(int idAppUser, string tagId);

        Task<string> GetGoogleTagManagerAsync(int idAppUser);

        Task<int> SetGoogleTagManagerAsync(int idAppUser, string tagId);

        Task<string> GetGoogleMapsAsync(int idAppUser);

        Task<int> SetGoogleMapsAsync(int idAppUser, string apiKey);

        #region Agent's Website Design Studio - Settings - Domain Name tab

        Task<bool> GetDomainStatusCheckAsync(int idAppUser);

		Task<AgentDomainInfo> GetDomainNameAsync(int idAppUser);

		Task<int> SetDomainNameAsync(int idAppUser, string domainName);


		Task<int> GetSslTicketStatusAsync(int idAppUser);

		Task<bool> GetSslIsAddedStatusAsync(int idAppUser);

		Task<int> SetSslCertificateAsync(int idAppUser, bool isSslAdded);

		#endregion Agent's Website Design Studio - Settings - Domain Name tab
	}
}
