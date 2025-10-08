using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IMediaCarouselBL
	{
		Task<IEnumerable<Slide>> GetBrokerSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null);

		Task<IEnumerable<Slide>> GetListingSlidesAsync(ApplicationUser user);

		Task<IEnumerable<Slide>> GetSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null);

		Task<bool> SlidesActivationAsync(int idAppUser, int? id, bool? all, bool listings, bool neighborhoods, bool custom, bool activate, bool isAgent = true);

		Task<bool> ReorderSlidesAsync(ApplicationUser user, int id, int newOrderNo);

		Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption, bool isAgent = true);

		Task<DisplayOption> GetDisplayOptionAsync(int idAppUser, bool isAgent = true);

		Task<bool> DeleteSlideAsync(int idAppUser, int id, bool isAgent = true);

		Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing, bool isAgent = true);

		Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide, bool isAgent = true);

		Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true);

		Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true);

		Task<IEnumerable<Location>> GetVideoLocationsAsync(int idAppUser, bool isAgent = true);

		Task<IEnumerable<Slide>> GetVideosByLocationAsync(int idAppUser, int idRegion, bool isAgent = true);
	}
}
