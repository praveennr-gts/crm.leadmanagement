using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface IMediaCarouselBL
	{
		Task<IEnumerable<Slide>> GetBrokerSlidesAsync(int idAppUser, string type = null);

		Task<IEnumerable<Slide>> GetListingSlidesFromFeedAsync(int idAppUser, bool isAgent);

		Task<IEnumerable<Slide>> GetAgentSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null);

		Task<bool> SlidesActivationAsync(int idAppUser, int? idSlide, bool? allSlides, bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides, bool isAgent = true);
		
		Task<bool> BrokerSlidesActivationAsync(int idAppUser, int? idSlide, bool? allSlides, bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides);

		Task<bool> ReorderSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo, bool isAgent = true);

		Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption, bool isAgent = true);

		Task<DisplayOption> GetDisplayOptionAsync(int idAppUser, bool isAgent = true);

		Task<bool> DeleteSlideAsync(int idAppUser, int idSlide, bool isAgent = true);

		Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing, bool isAgent = true);

		Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide, bool isAgent = true);

		Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? idSlide, string title, string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true);

		Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? idSlide, string title, string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true);

		Task<IEnumerable<Location>> GetVideoLocationsAsync(int idAppUser, bool isAgent = true);

		Task<IEnumerable<Slide>> GetVideosByLocationAsync(int idAppUser, int idRegion, bool isAgent = true);

		Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser);

		Task<bool> AutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate);

		Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser);

		Task<bool> SetHasNewListingsBeenAddedAsync(int idAppUser, bool status);

		Task<bool> CheckNewFeedListings(int idAppUser);

		Task<bool> CheckNewFeedListingsThrottled(int idAppUser);

		/// <summary>
		/// Reconciles one user's listing slides against the current feed: removes what no longer
		/// belongs, activates what is new, and falls back to brokerage listings when the carousel
		/// would otherwise run empty.
		/// </summary>
		Task<UserSyncOutcome> SyncListingSlidesAsync(SlideSyncContext context);

		/// <summary>
		/// Fills an empty carousel from the brokerage's top listings. Exposed so the agent creation
		/// flow seeds a new carousel through the same path.
		/// </summary>
		Task<bool> ApplyBrokerFallbackAsync(SlideSyncContext context, UserSyncOutcome outcome);

		/// <summary>
		/// Removes brokerage-sourced slides once the agent has listings of their own.
		/// </summary>
		Task<bool> EnforceMutualExclusivityAsync(SlideSyncContext context, UserSyncOutcome outcome);

		/// <summary>
		/// The brokerage's listings, as listing slides, for the Broker Listings picker.
		/// </summary>
		/// <remarks>
		/// Scoped to the brokerage rather than to the logged-in user, so an agent gets the
		/// brokerage's listings rather than their own. Returns listing slides only - never custom,
		/// location or neighborhood slides - and persists nothing. Slides already on the carousel
		/// come back active so the picker can show what is running.
		/// </remarks>
		Task<IEnumerable<Slide>> GetBrokerListingSlidesAsync(int idAppUser, bool isAgent);

		/// <summary>
		/// Which set of listings the carousel is built from: "AgentListings" or "BrokerListings".
		/// </summary>
		Task<string> GetListingSourceAsync(int idAppUser, bool isAgent = true);

		/// <summary>
		/// Records which set of listings the carousel is built from, removing the listing slides
		/// belonging to the previous source. Other slide types are left alone.
		/// </summary>
		Task<bool> SetListingSourceAsync(int idAppUser, string listingSource, bool isAgent = true, bool removeExistingListingSlides = true);

		/// <summary>
		/// Puts brokerage listings from the picker onto the carousel - one, or all when idSlide is
		/// null and idListing empty. Picker slides are not in the database, so this creates them:
		/// active, origin BrokerSelected, positioned by the user's insertion strategy. Refuses unless
		/// the carousel source is BrokerListings.
		/// </summary>
		Task<bool> ActivateBrokerListingSlideAsync(int idAppUser, int? idSlide, string idListing, bool isAgent);

		/// <summary>
		/// Takes brokerage listings off the carousel by deleting their slides - one, or all when
		/// idSlide is null. Listing slides have no inactive state.
		/// </summary>
		Task<bool> DeactivateBrokerListingSlideAsync(int idAppUser, int? idSlide, bool isAgent);
	}
}
