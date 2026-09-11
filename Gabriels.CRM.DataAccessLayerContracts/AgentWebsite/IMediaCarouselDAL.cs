using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface IMediaCarouselDAL
	{
		Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type, bool isAgent = true);

		Task<int> SlidesActivationAllAsync(int idAppUser, bool activate, bool isAgent = true);

		Task<int> SlidesActivationByIdAsync(int idAppUser, bool activate, int idSlide, bool isAgent = true);

		Task<int> SlidesActivationByTabAsync(int idAppUser, bool activate, bool listings, bool neighborhoods, bool custom, bool isAgent = true);

		Task<int> SetDisplayOptionAsync(int idAppUser, DisplayOptionInfo displayOptionInfo, bool isAgent = true);

		Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser, bool isAgent = true);

		Task<int> DeleteSlideAsync(int idAppUser, int idSlide, bool isAgent = true);

		/// <summary>
		/// Deletes several slides from one carousel in a single call: one owner-checked delete, one
		/// OrderNo renumbering, one change-log row. Returns how many were actually deleted - unlike
		/// DeleteSlideAsync, whose return value sums every statement in the procedure.
		/// </summary>
		Task<int> DeleteSlidesAsync(int idAppUser, IEnumerable<int> idSlides, bool isAgent = true);

		Task<IEnumerable<SlideInfo>> GetListingSlideSettingsAsync(int idAppUser, string idListing, bool isAgent = true);

		Task<IEnumerable<int>> SetSlideSettingsAsync(int idAppUser, SlideInfo slideInfo, bool isAgent = true);

		Task<int> SetImageSlideSettingsAsync(int idAppUser, int? idSlide, string title, string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true);

		Task<int> SetVideoSlideSettingsAsync(int idAppUser, int? idSlide, string title, string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true);

		Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo, bool isAgent = true);

		Task<IEnumerable<LocationInfo>> GetVideoLocationsAsync(int idAppUser, bool isAgent = true);

		Task<IEnumerable<SlideInfo>> GetVideosByLocationAsync(int idAppUser, int idRegion, bool isAgent = true);

		Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser);

		Task<int> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate);

		[Obsolete]
		Task<string> GetFeedListingIdsAsync(int idAppUser);

		[Obsolete]
		Task<int> SetFeedListingIdsAsync(int idAppUser, string feedListingIds);

		Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser);

		Task<int> SetHasNewListingsBeenAddedAsync(int idAppUser, bool status);

		Task<DateTime?> GetLastFeedListingIdsCheckUtcAsync(int idAppUser);

		Task<int> SetLastFeedListingIdsCheckUtcAsync(int idAppUser, DateTime utcNow);
	}
}
