using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IMediaCarouselBL
	{
		Task<IEnumerable<Slide>> GetSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null);

		Task<bool> SlidesActivationAsync(int idAppUser, int? id, bool? all,
			bool listings, bool neighborhoods, bool custom, bool activate);

		Task<bool> ReorderSlidesAsync(ApplicationUser user, int id, int newOrderNo);

		Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption);

		Task<DisplayOption> GetDisplayOptionAsync(int idAppUser);

		Task<bool> DeleteSlideAsync(int idAppUser, int id);

		Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing);

		Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide);

		Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo);

		Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo);

		Task<IEnumerable<Location>> GetVideoLocationsAsync(int idAppUser);

		Task<IEnumerable<Slide>> GetVideosByLocationAsync(int idAppUser, string idRegion);
	}
}
