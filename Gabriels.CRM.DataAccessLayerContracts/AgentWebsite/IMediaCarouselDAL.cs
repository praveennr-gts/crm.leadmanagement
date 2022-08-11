using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IMediaCarouselDAL
	{
		Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type);

		Task<int> SlidesActivationAllSync(int idAppUser, bool activate);

		Task<int> SlidesActivationByIdSync(int idAppUser, bool activate, int id);

		Task<int> SlidesActivationByTabSync(int idAppUser, bool activate, 
			bool listings, bool neighborhoods, bool custom);

		Task<int> SetDisplayOptionSync(int idAppUser, string activeMedia,
			string listing, string neighborhood, string custom);

		Task<DisplayOptionInfo> GetDisplayOptionSync(int idAppUser);

		Task<int> DeleteSlideSync(int idAppUser, int idSlide);

		Task<object> GetListingSlideSettingsSync(int idAppUser, string idListing);

		Task<int> SetListingSlideSettingsSync(int idAppUser, string idListing, string title, int orderNo);

		Task<int> SetImageSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo);

		Task<int> SetVideoSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo);

		Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo);
	}
}
