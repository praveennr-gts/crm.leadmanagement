using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	/// <summary>
	/// Media Carousel business logic.
	/// </summary>
	/// <remarks>
	/// Two things are kept apart throughout:
	///
	///   USER TYPE - agent or broker (ApplicationUser.IsBroker). Used only to refuse: an agent
	///               cannot work in the broker website studio.
	///   STUDIO    - agent website studio or broker website studio (WebsiteStudio). Chosen by which
	///               method you call. AgentWebsite* methods reach the agent's own carousel - or, for
	///               a broker, the brokerage's DEFAULT AGENT template, routed by the procedures
	///               themselves. BrokerWebsite* methods reach the brokerage's own website.
	/// </remarks>
	public interface IMediaCarouselBL
	{

		// ---- Agent website studio: the agent's own carousel; for a BROKER, the brokerage's default-agent template ----



		// slides

		Task<IEnumerable<Slide>> GetAgentWebsiteSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null);

		Task<bool> ActivateAgentWebsiteSlidesAsync(ApplicationUser user, int? idSlide, bool? allSlides, bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides);

		Task<bool> DeleteAgentWebsiteSlideAsync(ApplicationUser user, int idSlide);

		/// <param name="newOrderNo">The OrderNo the slide should have, 1-based - not a zero-based position.</param>
		Task<bool> ReorderAgentWebsiteSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo);



		// listing source and the Broker Listings picker

		/// <summary>
		/// Which set of listings the carousel is built from: "AgentListings" or "BrokerListings".
		/// </summary>
		Task<string> GetListingSourceAsync(int idAppUser, WebsiteStudio ws);

		/// <summary>
		/// Records which set of listings the carousel is built from, removing the listing slides
		/// belonging to the previous source. Other slide types are left alone.
		/// </summary>
		Task<bool> SetListingSourceAsync(int idAppUser, string listingSource, WebsiteStudio ws, bool removeExistingListingSlides = true);

		/// <summary>
		/// The brokerage's listings, as listing slides, for the Broker Listings picker.
		/// </summary>
		/// <remarks>
		/// Scoped to the brokerage rather than to the logged-in user, so an agent gets the
		/// brokerage's listings rather than their own. Returns listing slides only - never custom,
		/// location or neighborhood slides - and persists nothing. Slides already on the carousel
		/// come back active so the picker can show what is running.
		/// </remarks>
		Task<IEnumerable<Slide>> GetBrokerListingSlidesAsync(int idAppUser, WebsiteStudio ws);

		/// <summary>
		/// Puts brokerage listings from the picker onto the carousel - one, or all when idSlide is
		/// null and idListing empty. Picker slides are not in the database, so this creates them:
		/// active, origin BrokerSelected, positioned by the user's insertion strategy. Refuses unless
		/// the carousel source is BrokerListings.
		/// </summary>
		Task<bool> ActivateBrokerListingSlideAsync(int idAppUser, int? idSlide, string idListing, WebsiteStudio ws);

		/// <summary>
		/// Takes brokerage listings off the carousel by deleting their slides - one, or all when
		/// idSlide is null. Listing slides have no inactive state.
		/// </summary>
		Task<bool> DeactivateBrokerListingSlideAsync(int idAppUser, int? idSlide, WebsiteStudio ws);



		// display option

		Task<DisplayOption> GetAgentWebsiteDisplayOptionAsync(ApplicationUser user);

		Task<bool> SetAgentWebsiteDisplayOptionAsync(ApplicationUser user, DisplayOption displayOption);



		// slide settings

		Task<IEnumerable<Slide>> GetAgentWebsiteListingSlideSettingsAsync(ApplicationUser user, string idListing);

		Task<int> SetAgentWebsiteSlideSettingsAsync(ApplicationUser user, Slide slide);

		Task<bool> SetAgentWebsiteImageSlideSettingsAsync(ApplicationUser user, int? idSlide, string title, string clickThroughLink, string imageUrl, int orderNo);

		Task<bool> SetAgentWebsiteVideoSlideSettingsAsync(ApplicationUser user, int? idSlide, string title, string clickThroughLink, string imageUrl, string videoUrl, int orderNo);



		// video

		Task<IEnumerable<Location>> GetAgentWebsiteVideoLocationsAsync(ApplicationUser user);

		Task<IEnumerable<Slide>> GetAgentWebsiteVideosByLocationAsync(ApplicationUser user, int idRegion);




		// auto-activate and feed check

		Task<bool> GetAgentWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user);
		
		Task<bool> SetAgentWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user, bool autoActivate);
		
		/// <summary>
		/// Puts listings that appeared in the feed since the last check on the carousel, when the
		/// carousel auto-activates new listings. Same job as the nightly sync, on the same snapshot.
		/// True when the check completed - including when there was nothing new.
		/// </summary>
		Task<bool> CheckAgentWebsiteNewFeedListingsAsync(ApplicationUser user);
		
		Task<bool> GetAgentWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user);
		
		Task<bool> SetAgentWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user, bool status);
		


		
		// ---- Broker website studio: the brokerage's own carousel. Brokers only. ----



		// slides

		Task<IEnumerable<Slide>> GetBrokerWebsiteSlidesAsync(ApplicationUser user, string type = null);

		Task<bool> ActivateBrokerWebsiteSlidesAsync(ApplicationUser user, int? idSlide, bool? allSlides, bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides);

		Task<bool> DeleteBrokerWebsiteSlideAsync(ApplicationUser user, int idSlide);

		Task<bool> ReorderBrokerWebsiteSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo);



		// display option

		Task<DisplayOption> GetBrokerWebsiteDisplayOptionAsync(ApplicationUser user);

		Task<bool> SetBrokerWebsiteDisplayOptionAsync(ApplicationUser user, DisplayOption displayOption);



		// slide settings

		Task<IEnumerable<Slide>> GetBrokerWebsiteListingSlideSettingsAsync(ApplicationUser user, string idListing);

		Task<int> SetBrokerWebsiteSlideSettingsAsync(ApplicationUser user, Slide slide);

		Task<bool> SetBrokerWebsiteImageSlideSettingsAsync(ApplicationUser user, int? idSlide, string title, string clickThroughLink, string imageUrl, int orderNo);

		Task<bool> SetBrokerWebsiteVideoSlideSettingsAsync(ApplicationUser user, int? idSlide, string title, string clickThroughLink, string imageUrl, string videoUrl, int orderNo);



		// video

		Task<IEnumerable<Location>> GetBrokerWebsiteVideoLocationsAsync(ApplicationUser user);

		Task<IEnumerable<Slide>> GetBrokerWebsiteVideosByLocationAsync(ApplicationUser user, int idRegion);




		// auto-activate and feed check

		Task<bool> GetBrokerWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user);

		Task<bool> SetBrokerWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user, bool autoActivate);

		/// <summary>
		/// Puts listings that appeared in the feed since the last check on the carousel, when the
		/// carousel auto-activates new listings. Same job as the nightly sync, on the same snapshot.
		/// True when the check completed - including when there was nothing new.
		/// </summary>
		Task<bool> CheckBrokerWebsiteNewFeedListingsAsync(ApplicationUser user);

		Task<bool> GetBrokerWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user);

		Task<bool> SetBrokerWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user, bool status);


		
		// ---- Shared: listings feed and the nightly sync (MediaCarouselSync service) ----
		Task<IEnumerable<Slide>> GetListingSlidesFromFeedAsync(int idAppUser, WebsiteStudio ws);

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

	}
}
