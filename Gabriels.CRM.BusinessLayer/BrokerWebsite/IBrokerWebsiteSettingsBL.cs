using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public interface IBrokerWebsiteSettingsBL
	{
		Task<BrokerWebsiteSeo> GetSeoAsync(bool isDefault = false);

		Task<bool> SetSeoAsync(BrokerWebsiteSeo seo);

		Task<string> GetGoogleAnalyticsAsync();

		Task<bool> SetGoogleAnalyticsAsync(string tagId);

        Task<string> GetGoogleTagManagerAsync();

        Task<bool> SetGoogleTagManagerAsync(string tagId);

        Task<string> GetGoogleMapsAsync();

		Task<bool> SetGoogleMapsAsync(string apiKey);
	}
}
