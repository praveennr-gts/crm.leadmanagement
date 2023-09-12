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

		Task<int> SetDisplayOptionAsync(int idAppUser, DisplayOptionInfo displayOptionInfo);

		Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser);

		Task<int> DeleteSlideAsync(int idAppUser, int idSlide);

		Task<IEnumerable<SlideInfo>> GetListingSlideSettingsAsync(int idAppUser, string idListing);

		Task<IEnumerable<int>> SetSlideSettingsAsync(int idAppUser, SlideInfo slideInfo);

		Task<int> SetImageSlideSettingsAsync(int idAppUser, int? idSlide, string title, 
			string clickThroughLink, string imageUrl, int orderNo);

		Task<int> SetVideoSlideSettingsAsync(int idAppUser, int? idSlide, string title, 
			string clickThroughLink, string imageUrl, string videoUrl, int orderNo);

		Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo);

		Task<IEnumerable<LocationInfo>> GetVideoLocationsAsync(int idAppUser);

		Task<IEnumerable<SlideInfo>> GetVideosByLocationAsync(int idAppUser, int idRegion);
	}
}
