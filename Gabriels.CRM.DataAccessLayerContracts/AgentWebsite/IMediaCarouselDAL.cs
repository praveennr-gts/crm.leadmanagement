using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IMediaCarouselDAL
	{
		Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type);

		Task<int> SlidesActivationAllAsync(int idAppUser, bool activate);

		Task<int> SlidesActivationByIdAsync(int idAppUser, bool activate, int id);

		Task<int> SlidesActivationByTabAsync(int idAppUser, bool activate, 
			bool listings, bool neighborhoods, bool custom);

		Task<int> SetDisplayOptionAsync(int idAppUser, string activeMedia,
			string listing, string neighborhood, string custom);

		Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser);

		Task<int> DeleteSlideAsync(int idAppUser, int idSlide);

		Task<object> GetListingSlideSettingsAsync(int idAppUser, string idListing);

		Task<int> SetListingSlideSettingsAsync(int idAppUser, string idListing, string title, int orderNo);

		Task<int> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo);

		Task<int> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo);

		Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo);
	}
}
