using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
	public interface IBrokerWebsiteSettingsDAL
	{
		Task<BrokerWebsiteSeoInfo> GetSeoAsync(int idAppUser);

		Task<BrokerWebsiteSeoInfo> GetDefaultSeoAsync(int idAppUser);

		Task<int> SetSeoAsync(int idAppUser, BrokerWebsiteSeoInfo seo);


		Task<string> GetGoogleAnalyticsAsync(int idAppUser);

		Task<int> SetGoogleAnalyticsAsync(int idAppUser, string tagId);

        Task<string> GetGoogleTagManagerAsync(int idAppUser);

        Task<int> SetGoogleTagManagerAsync(int idAppUser, string tagId);

        Task<string> GetGoogleMapsAsync(int idAppUser);

		Task<int> SetGoogleMapsAsync(int idAppUser, string apiKey);
	}
}
