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
	///   USER TYPE - agent or broker (ApplicationUser.IsAgent; every non-agent is a broker). Used
	///               only to refuse: an agent cannot work in the broker website studio.
	///   STUDIO    - agent website studio or broker website studio (WebsiteStudio). Chosen by which
	///               method you call. AgentWebsite* methods reach the agent's own carousel - or, for
	///               a broker, the brokerage's DEFAULT AGENT template, routed by the procedures
	///               themselves. BrokerWebsite* methods reach the brokerage's own website.
	/// </remarks>
	public interface IMediaCarouselBL
	{

		// ---- Agent website studio: the agent's own carousel; for a BROKER, the brokerage's default-agent template ----



		// slides

		/// <summary>
		/// The agent website's slides. For a broker this is the brokerage's DEFAULT AGENT carousel -
		/// the AgentWebsite procedures route a broker id there themselves.
		/// </summary>
		/// <param name="user">the logged-in user</param>
		/// <param name="type">the parameter sent from the UI; null returns every type</param>
		/// <param name="adminApiUrl">URL used for retrieving neighborhood slides</param>
		/// <returns>The carousel's slides: the persisted ones, plus feed candidates among the listing slides.</returns>
		Task<IEnumerable<Slide>> GetAgentWebsiteSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null);

		/// <summary>
		/// Activates or deactivates slides on the carousel: one slide, or whole groups by type.
		/// Activating positions a slide by the display option; deactivating takes it off and closes
		/// the gap. Listing slides have no inactive state - activating creates the row from the feed,
		/// deactivating deletes it.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idSlide">One slide to act on: a persisted IdSlide or, when activating, a feed candidate's synthetic id. Null acts on the groups the flags select.</param>
		/// <param name="allSlides">True to act on every slide type; the three type flags are then ignored.</param>
		/// <param name="allListingSlides">True to act on the listing slides; when activating, every feed candidate with an image is created too.</param>
		/// <param name="allNeighborhoodSlides">True to act on the neighborhood slides.</param>
		/// <param name="allCustomSlides">True to act on the custom slides.</param>
		/// <param name="activateSlides">True to activate, false to deactivate.</param>
		/// <returns>True when the carousel ends in the requested state, including when nothing had to change; false when a feed candidate was not found or a save failed.</returns>
		Task<bool> ActivateAgentWebsiteSlidesAsync(ApplicationUser user, int? idSlide, bool? allSlides, bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides);

		/// <summary>
		/// Deletes one slide from the carousel. The stored procedure renumbers the remaining active
		/// slides.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idSlide">The persisted slide to delete.</param>
		/// <returns>True when a row was deleted.</returns>
		Task<bool> DeleteAgentWebsiteSlideAsync(ApplicationUser user, int idSlide);

		/// <summary>
		/// Moves an active slide to a new position among the carousel's active slides.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idSlide">The persisted, active slide to move.</param>
		/// <param name="newOrderNo">The OrderNo the slide should have, 1-based - not a zero-based position.</param>
		/// <returns>True when the slide is at the requested position, including when it already was;
		/// false for an inactive or unknown slide, or a position outside 1 to the number of active slides.</returns>
		Task<bool> ReorderAgentWebsiteSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo);



		// listing source and the Broker Listings picker

		/// <summary>
		/// Which set of listings the carousel is built from: "AgentListings" or "BrokerListings".
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		Task<string> GetListingSourceAsync(int idAppUser, WebsiteStudio ws);

		/// <summary>
		/// Records which set of listings the carousel is built from, removing the listing slides
		/// belonging to the previous source. Other slide types are left alone.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="listingSource">"AgentListings" or "BrokerListings".</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="removeExistingListingSlides">
		/// Pass false only when the caller has already dealt with the existing slides itself.
		/// </param>
		Task<bool> SetListingSourceAsync(int idAppUser, string listingSource, WebsiteStudio ws, bool removeExistingListingSlides = true);

		/// <summary>
		/// The brokerage's listings, as listing slides, for the Broker Listings picker.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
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
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idSlide">The id the picker returned - real or synthetic. Null with no idListing means all.</param>
		/// <param name="idListing">Preferred for a single slide: the listing id, which is stable either way.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		Task<bool> ActivateBrokerListingSlideAsync(int idAppUser, int? idSlide, string idListing, WebsiteStudio ws);

		/// <summary>
		/// Takes brokerage listings off the carousel by deleting their slides - one, or all when
		/// idSlide is null. Listing slides have no inactive state.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idSlide">The REAL id, as returned by the picker once the slide is on the carousel. Null means all.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		Task<bool> DeactivateBrokerListingSlideAsync(int idAppUser, int? idSlide, WebsiteStudio ws);



		// display option

		/// <summary>
		/// The carousel's display options, or the defaults when none are stored.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>The display options; never null.</returns>
		Task<DisplayOption> GetAgentWebsiteDisplayOptionAsync(ApplicationUser user);

		/// <summary>
		/// Saves the display-option form. The form does not own the listing source -
		/// setListingSource does - so the stored source is carried over instead of taken from the
		/// request. For a broker this is the default-agent template, which is brokerage-sourced by
		/// definition: it is always saved as BrokerListings, so a row written wrongly by an earlier
		/// build corrects itself on the next save.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="displayOption">The options from the form. Its ListingSource is not used - the stored source is kept.</param>
		/// <returns>True when the options were saved.</returns>
		Task<bool> SetAgentWebsiteDisplayOptionAsync(ApplicationUser user, DisplayOption displayOption);



		// slide settings

		/// <summary>
		/// The saved slide settings of one listing on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idListing">The listing whose slide settings to read.</param>
		/// <returns>The listing's slides as stored; empty when it has none.</returns>
		Task<IEnumerable<Slide>> GetAgentWebsiteListingSlideSettingsAsync(ApplicationUser user, string idListing);

		/// <summary>
		/// Creates or updates one slide from the slide-settings form.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="slide">The slide to save; IdSlide 0 creates a new custom or neighborhood slide. A listing slide must already be on the carousel.</param>
		/// <returns>The IdSlide of the saved slide; 0 for a listing slide that is not on the carousel.</returns>
		Task<int> SetAgentWebsiteSlideSettingsAsync(ApplicationUser user, Slide slide);



		// video

		/// <summary>
		/// The regions that location videos can be chosen from.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>The regions.</returns>
		Task<IEnumerable<Location>> GetAgentWebsiteVideoLocationsAsync(ApplicationUser user);

		/// <summary>
		/// The location videos available for one region, as slides to choose from.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idRegion">The region to list videos for.</param>
		/// <returns>The region's videos, as slides.</returns>
		Task<IEnumerable<Slide>> GetAgentWebsiteVideosByLocationAsync(ApplicationUser user, int idRegion);



		// auto-activate and feed check

		/// <summary>
		/// Whether listings that appear in the feed are put on the carousel automatically.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>True when they are.</returns>
		Task<bool> GetAgentWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user);
		
		/// <summary>
		/// Turns automatic activation of new feed listings on or off.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="autoActivate">True to put new feed listings on the carousel automatically.</param>
		/// <returns>True when the setting was saved.</returns>
		Task<bool> SetAgentWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user, bool autoActivate);
		
		/// <summary>
		/// Puts listings that appeared in the feed since the last check on the carousel, when the
		/// carousel auto-activates new listings. Same job as the nightly sync, on the same snapshot.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>True when the check completed - including when there was nothing new.</returns>
		Task<bool> CheckAgentWebsiteNewFeedListingsAsync(ApplicationUser user);
		
		/// <summary>
		/// Whether the "new listings were added" flag is raised - the notice the UI shows once new
		/// feed listings have been put on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>True when the flag is raised.</returns>
		Task<bool> GetAgentWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user);
		
		/// <summary>
		/// Raises or clears the "new listings were added" flag.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="status">True to raise the flag, false to clear it.</param>
		/// <returns>True when the flag was saved.</returns>
		Task<bool> SetAgentWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user, bool status);
		

		
		// ---- Broker website studio: the brokerage's own carousel. Brokers only. ----



		// slides

		/// <summary>
		/// The brokerage's own carousel. Listing slides are built from the brokerage feed and merged
		/// with what is saved; other types come straight from the database.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="type">The slide type to return - listing, neighborhood or custom; null returns every type.</param>
		/// <returns>The carousel's slides; empty for an agent.</returns>
		Task<IEnumerable<Slide>> GetBrokerWebsiteSlidesAsync(ApplicationUser user, string type = null);

		/// <summary>
		/// Activates or deactivates slides on the carousel: one slide, or whole groups by type.
		/// Activating positions a slide by the display option; deactivating takes it off and closes
		/// the gap. Listing slides have no inactive state - activating creates the row from the feed,
		/// deactivating deletes it.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idSlide">One slide to act on: a persisted IdSlide or, when activating, a feed candidate's synthetic id. Null acts on the groups the flags select.</param>
		/// <param name="allSlides">True to act on every slide type; the three type flags are then ignored.</param>
		/// <param name="allListingSlides">True to act on the listing slides; when activating, every feed candidate with an image is created too.</param>
		/// <param name="allNeighborhoodSlides">True to act on the neighborhood slides.</param>
		/// <param name="allCustomSlides">True to act on the custom slides.</param>
		/// <param name="activateSlides">True to activate, false to deactivate.</param>
		/// <returns>True when the carousel ends in the requested state, including when nothing had to change; false when a feed candidate was not found or a save failed. Always false for an agent.</returns>
		Task<bool> ActivateBrokerWebsiteSlidesAsync(ApplicationUser user, int? idSlide, bool? allSlides, bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides);

		/// <summary>
		/// Deletes one slide from the carousel. The stored procedure renumbers the remaining active
		/// slides.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idSlide">The persisted slide to delete.</param>
		/// <returns>True when a row was deleted. Always false for an agent.</returns>
		Task<bool> DeleteBrokerWebsiteSlideAsync(ApplicationUser user, int idSlide);

		/// <summary>
		/// Moves an active slide to a new position among the carousel's active slides.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idSlide">The persisted, active slide to move.</param>
		/// <param name="newOrderNo">The OrderNo the slide should have, 1-based - not a zero-based position.</param>
		/// <returns>True when the slide is at the requested position, including when it already was; false for an inactive or unknown slide, or a position outside 1 to the number of active slides. Always false for an agent.</returns>
		Task<bool> ReorderBrokerWebsiteSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo);



		// display option

		/// <summary>
		/// The carousel's display options, or the defaults when none are stored.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>The display options, or the defaults when none are stored; null for an agent.</returns>
		Task<DisplayOption> GetBrokerWebsiteDisplayOptionAsync(ApplicationUser user);

		/// <summary>
		/// Saves the brokerage website's display-option form, keeping the stored listing source for
		/// the same reason as the agent studio.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="displayOption">The options from the form. Its ListingSource is not used - the stored source is kept.</param>
		/// <returns>True when the options were saved. False for an agent.</returns>
		Task<bool> SetBrokerWebsiteDisplayOptionAsync(ApplicationUser user, DisplayOption displayOption);



		// slide settings

		/// <summary>
		/// The saved slide settings of one listing on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idListing">The listing whose slide settings to read.</param>
		/// <returns>The listing's slides as stored; empty when it has none, and for an agent.</returns>
		Task<IEnumerable<Slide>> GetBrokerWebsiteListingSlideSettingsAsync(ApplicationUser user, string idListing);

		/// <summary>
		/// Creates or updates one slide from the slide-settings form.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="slide">The slide to save; IdSlide 0 creates a new custom or neighborhood slide. A listing slide must already be on the carousel.</param>
		/// <returns>The IdSlide of the saved slide; 0 for an agent, and for a listing slide that is not on the carousel.</returns>
		Task<int> SetBrokerWebsiteSlideSettingsAsync(ApplicationUser user, Slide slide);



		// video

		/// <summary>
		/// The regions that location videos can be chosen from.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>The regions; empty for an agent.</returns>
		Task<IEnumerable<Location>> GetBrokerWebsiteVideoLocationsAsync(ApplicationUser user);

		/// <summary>
		/// The location videos available for one region, as slides to choose from.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idRegion">The region to list videos for.</param>
		/// <returns>The region's videos, as slides; empty for an agent.</returns>
		Task<IEnumerable<Slide>> GetBrokerWebsiteVideosByLocationAsync(ApplicationUser user, int idRegion);



		// auto-activate and feed check

		/// <summary>
		/// Whether listings that appear in the feed are put on the carousel automatically.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>True when they are. Always false for an agent.</returns>
		Task<bool> GetBrokerWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user);

		/// <summary>
		/// Turns automatic activation of new feed listings on or off.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="autoActivate">True to put new feed listings on the carousel automatically.</param>
		/// <returns>True when the setting was saved. Always false for an agent.</returns>
		Task<bool> SetBrokerWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user, bool autoActivate);

		/// <summary>
		/// Puts listings that appeared in the feed since the last check on the carousel, when the
		/// carousel auto-activates new listings. Same job as the nightly sync, on the same snapshot.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>True when the check completed - including when there was nothing new.</returns>
		Task<bool> CheckBrokerWebsiteNewFeedListingsAsync(ApplicationUser user);

		/// <summary>
		/// Whether the "new listings were added" flag is raised - the notice the UI shows once new
		/// feed listings have been put on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>True when the flag is raised. Always false for an agent.</returns>
		Task<bool> GetBrokerWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user);

		/// <summary>
		/// Raises or clears the "new listings were added" flag.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="status">True to raise the flag, false to clear it.</param>
		/// <returns>True when the flag was saved. Always false for an agent.</returns>
		Task<bool> SetBrokerWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user, bool status);


		
		// ---- Shared: the nightly sync (MediaCarouselSync service) ----

		/// <summary>
		/// Reconciles one user's listing slides against the current feed: removes what no longer
		/// belongs, activates what is new, and falls back to brokerage listings when the carousel
		/// would otherwise run empty.
		/// </summary>
		/// <param name="context">Per-user inputs and live slide counters.</param>
		Task<UserSyncOutcome> SyncListingSlidesAsync(SlideSyncContext context);

		/// <summary>
		/// Fills an empty carousel from the brokerage's top listings. Exposed so the agent creation
		/// flow seeds a new carousel through the same path.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		Task<bool> ApplyBrokerFallbackAsync(SlideSyncContext context, UserSyncOutcome outcome);

		/// <summary>
		/// Removes brokerage-sourced slides once the agent has listings of their own.
		/// </summary>
		/// <param name="context">The carousel being reconciled, and the run it belongs to.</param>
		/// <param name="outcome">Collects this carousel's counters, alerts and audit entries for the run.</param>
		Task<bool> EnforceMutualExclusivityAsync(SlideSyncContext context, UserSyncOutcome outcome);

	}
}
