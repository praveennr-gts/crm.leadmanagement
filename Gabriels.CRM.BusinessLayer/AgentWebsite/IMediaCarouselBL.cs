using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IMediaCarouselBL
	{
		Task<IEnumerable<Slide>> GetSlidesAsync(int idAppUser, string type = null);

		Task<bool> SlidesActivationSync(int idAppUser, int? id, bool? all,
			bool listings, bool neighborhoods, bool custom, bool activate);

		Task<bool> ReorderSlidesSync(int idAppUser, int id, int newOrderNo);

		Task<bool> SetDisplayOptionSync(int idAppUser, string activeMedia,
			string listing, string neighborhood, string custom);

		Task<DisplayOption> GetDisplayOptionSync(int idAppUser);

		Task<bool> DeleteSlideSync(int idAppUser, int id);

		Task<IEnumerable<Slide>> GetListingSlideSettingsSync(int idAppUser, string idListing);

		Task<bool> SetListingSlideSettingsSync(int idAppUser, string idListing, string title, int orderNo);

		Task<bool> SetImageSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo);

		Task<bool> SetVideoSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo);
	}
}
