using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
    public interface IAgentWebsiteSettingsBL
    {
        Task<AgentWebsiteSeo> GetSeoAsync(bool isDefault = false);

        Task<bool> SetSeoAsync(AgentWebsiteSeo seo);

        Task<string> GetGoogleAnalyticsAsync();

        Task<bool> SetGoogleAnalyticsAsync(string tagId);

        Task<string> GetGoogleTagManagerAsync();

        Task<bool> SetGoogleTagManagerAsync(string tagId);

        Task<string> GetGoogleMapsAsync();

        Task<bool> SetGoogleMapsAsync(string apiKey);

        #region Agent's Website Design Studio - Settings - Domain Name tab

        Task<bool> GetDomainStatusCheckAsync();

        Task<AgentDomain> GetDomainNameAsync();

        Task<bool> SetDomainNameAsync(string domainName);

        Task<string> GetSslTicketStatusAsync();

        Task<bool> GetSslIsAddedStatusAsync();

        Task<bool> SetSslCertificateAsync(bool isSslAdded);

        #endregion Agent's Website Design Studio - Settings - Domain Name tab
	}
}
