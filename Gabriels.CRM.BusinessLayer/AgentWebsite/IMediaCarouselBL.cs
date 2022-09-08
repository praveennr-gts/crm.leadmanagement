using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IMediaCarouselBL
	{
		Task<IEnumerable<Slide>> GetSlidesAsync(int idAppUser, string type = null);

		Task<bool> SlidesActivationAsync(int idAppUser, int? id, bool? all,
			bool listings, bool neighborhoods, bool custom, bool activate);

		Task<bool> ReorderSlidesAsync(int idAppUser, int id, int newOrderNo);

		Task<bool> SetDisplayOptionAsync(int idAppUser, string activeMedia,
			string listing, string neighborhood, string custom);

		Task<DisplayOption> GetDisplayOptionAsync(int idAppUser);

		Task<bool> DeleteSlideAsync(int idAppUser, int id);

		Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing);

		Task<bool> SetListingSlideSettingsAsync(int idAppUser, string idListing, string title, int orderNo);

		Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo);

		Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo);
	}
}
