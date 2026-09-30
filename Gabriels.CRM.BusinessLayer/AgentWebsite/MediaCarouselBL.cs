using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.AgentWebsite.Insertion;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	/// <summary>
	/// Media Carousel business logic.
	/// </summary>
	public partial class MediaCarouselBL : BaseBL, IMediaCarouselBL
	{
		/// <summary>
		/// TODO: To consider - Throttling strategy options:
		/// * 15 min (recommended)	=>	Normal dashboard usage
		/// * 30–60 min			=>	Large ES feeds
		/// * Once per day	=>	Very heavy processing
		/// * Background job only	=>	Enterprise scale
		/// </summary>

		private readonly IAgentWebsiteMediaCarouselDAL _agentWebsiteDAL;
		private readonly IBrokerWebsiteMediaCarouselDAL _brokerWebsiteDAL;
		private readonly IListingsBL _listingsBL;
		private readonly IAdminToolBL _adminToolBL;
		private readonly IWebsiteManagementDAL _websiteManagementDAL;
		private readonly IFeedSnapshotDAL _feedSnapshotDAL;

		/// <summary>
		/// Creates the Media Carousel business layer over both website studios.
		/// </summary>
		/// <param name="agentWebsiteDAL">Data access for the agent website studio - the usp_CRM_AgentWebsiteMediaCarousel_* procedures.</param>
		/// <param name="brokerWebsiteDAL">Data access for the broker website studio - the usp_CRM_BrokerWebsiteMediaCarousel_* procedures.</param>
		/// <param name="listingsBL">The ElasticSearch listing feeds that listing slides are built from.</param>
		/// <param name="adminToolBL">The Admin API client that supplies an agent's neighborhoods from Affinity.</param>
		/// <param name="websiteManagementDAL">Website data; tells whether an agent website has ever been published.</param>
		/// <param name="feedSnapshotDAL">The daily feed snapshots that new listings are detected against.</param>
		public MediaCarouselBL(IAgentWebsiteMediaCarouselDAL agentWebsiteDAL,
			IBrokerWebsiteMediaCarouselDAL brokerWebsiteDAL,
			IListingsBL listingsBL, 
			IAdminToolBL adminToolBL,
			IWebsiteManagementDAL websiteManagementDAL,
			IFeedSnapshotDAL feedSnapshotDAL)
		{
			_agentWebsiteDAL = agentWebsiteDAL;
			_brokerWebsiteDAL = brokerWebsiteDAL;
			_listingsBL = listingsBL;
			_adminToolBL = adminToolBL;
			_websiteManagementDAL = websiteManagementDAL;
			_feedSnapshotDAL = feedSnapshotDAL;
		}

		/// <summary>
		/// The data access for a studio. The single point where the two are told apart.
		/// </summary>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private IWebsiteMediaCarouselDAL WebsiteStudioDAL(WebsiteStudio ws)
			=> ws == WebsiteStudio.AgentWebsite
				? (IWebsiteMediaCarouselDAL)_agentWebsiteDAL
				: _brokerWebsiteDAL;

		/// <summary>
		/// USER TYPE check. Broker-studio methods refuse agents: an agent's context resolves to their
		/// brokerage's IdWebsite, so without this an agent in the broker studio would read and write
		/// the brokerage's own carousel.
		/// </summary>
		/// <param name="user">The logged-in user.</param>
		private static bool IsBrokerUser(ApplicationUser user)
		{
			if (user?.IsAgent == false)
			{
				return true;
			}

			ExceptionLogger.LogInfo(new CRMException(
				$"MediaCarousel: IdAppUser {user?.IdAppUser} is an agent and called a broker website studio method - refused."));
			return false;
		}

		// ----------------------------------------------------------------------------------------
		// AGENT WEBSITE STUDIO - the agent's own carousel; for a BROKER, the brokerage's default-agent template
		// ----------------------------------------------------------------------------------------

		// ---- slides ----

		/// <summary>
		/// The agent website's slides. For a broker this is the brokerage's DEFAULT AGENT carousel -
		/// the AgentWebsite procedures route a broker id there themselves.
		/// </summary>
		/// <param name="user">the logged-in user</param>
		/// <param name="type">the parameter sent from the UI; null returns every type</param>
		/// <param name="adminApiUrl">URL used for retrieving neighborhood slides</param>
		public async Task<IEnumerable<Slide>> GetAgentWebsiteSlidesAsync(ApplicationUser user, string type = null,
			string adminApiUrl = null)
		{
			// Listing slides come from the feed: the database holds only the ACTIVE ones, and the
			// screen shows those merged with every other listing the user could pick.
			if (type == SlideType.listing.ToString())
			{
				return await GetListingSlidesFromFeedAsync(user.IdAppUser, WebsiteStudio.AgentWebsite);
			}

			var dbSlides = (await GetDbSlidesWithMappingAsync(user.IdAppUser, type,
				WebsiteStudio.AgentWebsite)).ToList();

			// Neighborhood slides are the one type still seeded into the database, from Affinity,
			// the first time an unpublished agent website is opened.
			if (await InitializeNeighborhoodSlidesAsync(user, adminApiUrl, type, dbSlides))
			{
				dbSlides = (await GetDbSlidesWithMappingAsync(user.IdAppUser, type,
					WebsiteStudio.AgentWebsite)).ToList();
			}

			if (!string.IsNullOrWhiteSpace(type))
			{
				return dbSlides;
			}

			var nonListingSlides = dbSlides.Where(slide => slide.Type != SlideType.listing.ToString()).ToList();
			var listingSlides = (await GetListingSlidesFromFeedAsync(user.IdAppUser,
				WebsiteStudio.AgentWebsite)).ToList();

			return nonListingSlides.Concat(listingSlides);
		}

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
		public async Task<bool> ActivateAgentWebsiteSlidesAsync(ApplicationUser user, int? idSlide, bool? allSlides,
			bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides)
			=> await SetSlidesActivationAsync(user.IdAppUser, idSlide, allSlides, allListingSlides,
				allNeighborhoodSlides, allCustomSlides, activateSlides, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Deletes one slide from the carousel. The stored procedure renumbers the remaining active
		/// slides.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idSlide">The persisted slide to delete.</param>
		/// <returns>True when a row was deleted.</returns>
		public async Task<bool> DeleteAgentWebsiteSlideAsync(ApplicationUser user, int idSlide)
			=> await DeleteSlideAsync(user.IdAppUser, idSlide, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Moves an active slide to a new position among the carousel's active slides.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idSlide">The persisted, active slide to move.</param>
		/// <param name="newOrderNo">The OrderNo the slide should have, 1-based - not a zero-based position.</param>
		/// <returns>True when the slide is at the requested position, including when it already was; false for an inactive or unknown slide, or a position outside 1 to the number of active slides.</returns>
		public async Task<bool> ReorderAgentWebsiteSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo)
			=> await ReorderSlidesAsync(user, idSlide, newOrderNo, WebsiteStudio.AgentWebsite);

		// ---- auto-activate and feed check ----

		/// <summary>
		/// Whether listings that appear in the feed are put on the carousel automatically.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>True when they are.</returns>
		public async Task<bool> GetAgentWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user)
			=> await GetAutoActivateNewListingSlidesAsync(user.IdAppUser, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Turns automatic activation of new feed listings on or off.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="autoActivate">True to put new feed listings on the carousel automatically.</param>
		/// <returns>True when the setting was saved.</returns>
		public async Task<bool> SetAgentWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user,
			bool autoActivate)
			=> await SetAutoActivateNewListingSlidesAsync(user.IdAppUser, autoActivate, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Puts listings that appeared in the feed since the last check on the carousel, when the
		/// carousel auto-activates new listings. Same job as the nightly sync, on the same snapshot.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>True when the check completed, including when there was nothing new; false when it failed.</returns>
		public async Task<bool> CheckAgentWebsiteNewFeedListingsAsync(ApplicationUser user)
			=> await CheckNewFeedListingsAsync(user.IdAppUser, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Whether the "new listings were added" flag is raised - the notice the UI shows once new
		/// feed listings have been put on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>True when the flag is raised.</returns>
		public async Task<bool> GetAgentWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user)
			=> await GetHasNewListingsBeenAddedAsync(user.IdAppUser, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Raises or clears the "new listings were added" flag.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="status">True to raise the flag, false to clear it.</param>
		/// <returns>True when the flag was saved.</returns>
		public async Task<bool> SetAgentWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user, bool status)
			=> await SetHasNewListingsBeenAddedAsync(user.IdAppUser, status, WebsiteStudio.AgentWebsite);

		// ---- display option ----

		/// <summary>
		/// The carousel's display options, or the defaults when none are stored.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>The display options; never null.</returns>
		public async Task<DisplayOption> GetAgentWebsiteDisplayOptionAsync(ApplicationUser user)
			=> await GetDisplayOptionAsync(user.IdAppUser, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Saves the display-option form. The form does not own the listing source -
		/// setListingSource does - so the stored source is carried over instead of taken from the
		/// request. For a broker this is the default-agent template, which is brokerage-sourced by
		/// definition: it is always saved as BrokerListings, so a row written wrongly by an earlier
		/// build corrects itself on the next save.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="displayOption">The options from the form. Its ListingSource is not used - the stored source is kept.</param>
		public async Task<bool> SetAgentWebsiteDisplayOptionAsync(ApplicationUser user, DisplayOption displayOption)
		{
			displayOption.ListingSource = user.IsAgent
				? await GetListingSourceAsync(user.IdAppUser, WebsiteStudio.AgentWebsite)
				: ListingSource.BrokerListings;

			return await SetDisplayOptionAsync(user.IdAppUser, displayOption, WebsiteStudio.AgentWebsite);
		}

		// ---- slide settings ----

		/// <summary>
		/// The saved slide settings of one listing on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idListing">The listing whose slide settings to read.</param>
		/// <returns>The listing's slides as stored; empty when it has none.</returns>
		public async Task<IEnumerable<Slide>> GetAgentWebsiteListingSlideSettingsAsync(ApplicationUser user,
			string idListing)
			=> await GetListingSlideSettingsAsync(user.IdAppUser, idListing, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// Creates or updates one slide from the slide-settings form.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="slide">The slide to save; IdSlide 0 creates a new custom or neighborhood slide. A listing slide must already be on the carousel.</param>
		/// <returns>The IdSlide of the saved slide; 0 for a listing slide that is not on the carousel.</returns>
		public async Task<int> SetAgentWebsiteSlideSettingsAsync(ApplicationUser user, Slide slide)
			=> await SetSlideSettingsAsync(user.IdAppUser, slide, WebsiteStudio.AgentWebsite);

		// ---- video ----

		/// <summary>
		/// The regions that location videos can be chosen from.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <returns>The regions.</returns>
		public async Task<IEnumerable<Location>> GetAgentWebsiteVideoLocationsAsync(ApplicationUser user)
			=> await GetVideoLocationsAsync(user.IdAppUser, WebsiteStudio.AgentWebsite);

		/// <summary>
		/// The location videos available for one region, as slides to choose from.
		/// </summary>
		/// <param name="user">The logged-in user. An agent works on their own carousel; a broker on the brokerage's default-agent template.</param>
		/// <param name="idRegion">The region to list videos for.</param>
		/// <returns>The region's videos, as slides.</returns>
		public async Task<IEnumerable<Slide>> GetAgentWebsiteVideosByLocationAsync(ApplicationUser user, int idRegion)
			=> await GetVideosByLocationAsync(user.IdAppUser, idRegion, WebsiteStudio.AgentWebsite);

		// ----------------------------------------------------------------------------------------
		// BROKER WEBSITE STUDIO - the brokerage's own carousel. Brokers only.
		// ----------------------------------------------------------------------------------------

		// ---- slides ----

		/// <summary>
		/// The brokerage's own carousel. Listing slides are built from the brokerage feed and merged
		/// with what is saved; other types come straight from the database.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="type">The slide type to return - listing, neighborhood or custom; null returns every type.</param>
		public async Task<IEnumerable<Slide>> GetBrokerWebsiteSlidesAsync(ApplicationUser user, string type = null)
			=> IsBrokerUser(user)
				? await GetBrokerSlidesAsync(user.IdAppUser, type)
				: Enumerable.Empty<Slide>();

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
		public async Task<bool> ActivateBrokerWebsiteSlidesAsync(ApplicationUser user, int? idSlide, bool? allSlides,
			bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides)
			=> IsBrokerUser(user)
			   && await SetSlidesActivationAsync(user.IdAppUser, idSlide, allSlides, allListingSlides,
				   allNeighborhoodSlides, allCustomSlides, activateSlides, WebsiteStudio.BrokerWebsite);

		/// <summary>
		/// Deletes one slide from the carousel. The stored procedure renumbers the remaining active
		/// slides.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idSlide">The persisted slide to delete.</param>
		/// <returns>True when a row was deleted. Always false for an agent.</returns>
		public async Task<bool> DeleteBrokerWebsiteSlideAsync(ApplicationUser user, int idSlide)
			=> IsBrokerUser(user) && await DeleteSlideAsync(user.IdAppUser, idSlide, WebsiteStudio.BrokerWebsite);

		/// <summary>
		/// Moves an active slide to a new position among the carousel's active slides.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idSlide">The persisted, active slide to move.</param>
		/// <param name="newOrderNo">The OrderNo the slide should have, 1-based - not a zero-based position.</param>
		/// <returns>True when the slide is at the requested position, including when it already was; false for an inactive or unknown slide, or a position outside 1 to the number of active slides. Always false for an agent.</returns>
		public async Task<bool> ReorderBrokerWebsiteSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo)
			=> IsBrokerUser(user) && await ReorderSlidesAsync(user, idSlide, newOrderNo, WebsiteStudio.BrokerWebsite);

		// ---- auto-activate and feed check ----

		/// <summary>
		/// Whether listings that appear in the feed are put on the carousel automatically.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>True when they are. Always false for an agent.</returns>
		public async Task<bool> GetBrokerWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user)
			=> IsBrokerUser(user)
			   && await GetAutoActivateNewListingSlidesAsync(user.IdAppUser, WebsiteStudio.BrokerWebsite);

		/// <summary>
		/// Turns automatic activation of new feed listings on or off.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="autoActivate">True to put new feed listings on the carousel automatically.</param>
		/// <returns>True when the setting was saved. Always false for an agent.</returns>
		public async Task<bool> SetBrokerWebsiteAutoActivateNewListingSlidesAsync(ApplicationUser user,
			bool autoActivate)
			=> IsBrokerUser(user) 
			   && await SetAutoActivateNewListingSlidesAsync(user.IdAppUser, autoActivate, WebsiteStudio.BrokerWebsite);

		/// <summary>
		/// Puts listings that appeared in the feed since the last check on the carousel, when the
		/// carousel auto-activates new listings. Same job as the nightly sync, on the same snapshot.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>True when the check completed, including when there was nothing new; false when it failed. Always false for an agent.</returns>
		public async Task<bool> CheckBrokerWebsiteNewFeedListingsAsync(ApplicationUser user)
			=> IsBrokerUser(user) && await CheckNewFeedListingsAsync(user.IdAppUser, WebsiteStudio.BrokerWebsite);

		/// <summary>
		/// Whether the "new listings were added" flag is raised - the notice the UI shows once new
		/// feed listings have been put on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>True when the flag is raised. Always false for an agent.</returns>
		public async Task<bool> GetBrokerWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user)
			=> IsBrokerUser(user) && await GetHasNewListingsBeenAddedAsync(user.IdAppUser, WebsiteStudio.BrokerWebsite);

		/// <summary>
		/// Raises or clears the "new listings were added" flag.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="status">True to raise the flag, false to clear it.</param>
		/// <returns>True when the flag was saved. Always false for an agent.</returns>
		public async Task<bool> SetBrokerWebsiteHasNewListingsBeenAddedAsync(ApplicationUser user, bool status)
			=> IsBrokerUser(user) 
			   && await SetHasNewListingsBeenAddedAsync(user.IdAppUser, status, WebsiteStudio.BrokerWebsite);

		// ---- display option ----

		/// <summary>
		/// The carousel's display options, or the defaults when none are stored.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>The display options, or the defaults when none are stored; null for an agent.</returns>
		public async Task<DisplayOption> GetBrokerWebsiteDisplayOptionAsync(ApplicationUser user)
			=> IsBrokerUser(user)
				? await GetDisplayOptionAsync(user.IdAppUser, WebsiteStudio.BrokerWebsite)
				: null;

		/// <summary>
		/// Saves the brokerage website's display-option form, keeping the stored listing source for
		/// the same reason as the agent studio.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="displayOption">The options from the form. Its ListingSource is not used - the stored source is kept.</param>
		public async Task<bool> SetBrokerWebsiteDisplayOptionAsync(ApplicationUser user, DisplayOption displayOption)
		{
			if (!IsBrokerUser(user))
			{
				return false;
			}

			displayOption.ListingSource = await GetListingSourceAsync(user.IdAppUser, WebsiteStudio.BrokerWebsite);

			return await SetDisplayOptionAsync(user.IdAppUser, displayOption, WebsiteStudio.BrokerWebsite);
		}

		// ---- slide settings ----

		/// <summary>
		/// The saved slide settings of one listing on the carousel.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idListing">The listing whose slide settings to read.</param>
		/// <returns>The listing's slides as stored; empty when it has none, and for an agent.</returns>
		public async Task<IEnumerable<Slide>> GetBrokerWebsiteListingSlideSettingsAsync(ApplicationUser user,
			string idListing)
			=> IsBrokerUser(user)
				? await GetListingSlideSettingsAsync(user.IdAppUser, idListing, WebsiteStudio.BrokerWebsite)
				: Enumerable.Empty<Slide>();

		/// <summary>
		/// Creates or updates one slide from the slide-settings form.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="slide">The slide to save; IdSlide 0 creates a new custom or neighborhood slide. A listing slide must already be on the carousel.</param>
		/// <returns>The IdSlide of the saved slide; 0 for an agent, and for a listing slide that is not on the carousel.</returns>
		public async Task<int> SetBrokerWebsiteSlideSettingsAsync(ApplicationUser user, Slide slide)
			=> IsBrokerUser(user)
				? await SetSlideSettingsAsync(user.IdAppUser, slide, WebsiteStudio.BrokerWebsite)
				: 0;

		// ---- video ----

		/// <summary>
		/// The regions that location videos can be chosen from.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <returns>The regions; empty for an agent.</returns>
		public async Task<IEnumerable<Location>> GetBrokerWebsiteVideoLocationsAsync(ApplicationUser user)
			=> IsBrokerUser(user)
				? await GetVideoLocationsAsync(user.IdAppUser, WebsiteStudio.BrokerWebsite)
				: Enumerable.Empty<Location>();

		/// <summary>
		/// The location videos available for one region, as slides to choose from.
		/// </summary>
		/// <param name="user">The logged-in user. Agents are refused.</param>
		/// <param name="idRegion">The region to list videos for.</param>
		/// <returns>The region's videos, as slides; empty for an agent.</returns>
		public async Task<IEnumerable<Slide>> GetBrokerWebsiteVideosByLocationAsync(ApplicationUser user, int idRegion)
			=> IsBrokerUser(user)
				? await GetVideosByLocationAsync(user.IdAppUser, idRegion, WebsiteStudio.BrokerWebsite)
				: Enumerable.Empty<Slide>();

		// ----------------------------------------------------------------------------------------
		// SHARED - the listings feed
		// ----------------------------------------------------------------------------------------

		/// <summary>
		/// A carousel's listing slides: the ones persisted and active, plus every listing from the
		/// feed that is not on the carousel yet, as an inactive candidate with a synthetic id.
		/// The carousel's listing source decides which feed.
		/// Used by both studios' slide lists and by the activation core;
		/// private since 24 Sep - nothing outside this class calls it.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private async Task<IEnumerable<Slide>> GetListingSlidesFromFeedAsync(int idAppUser, WebsiteStudio ws)
		{
			// The feed the carousel is built from - the listing source decides which.
			var listingSource = await GetListingSourceAsync(idAppUser, ws);
			var feedListings = ListingSource.IsBrokerListings(listingSource)
				? (await _listingsBL.GetBrokerListingsFeedAsync()).ToList()
				: (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();

			return await BuildListingSlidesFromFeedAsync(idAppUser, ws, feedListings);
		}

		/// <summary>
		/// Turns a feed into a carousel's listing slides: every persisted active slide, plus every
		/// listing in the feed that is not on the carousel yet, as an inactive candidate with a
		/// synthetic id.
		/// The one builder for both lists:
		///		- the studio screens (through GetListingSlidesFromFeedAsync, feed chosen by the listing source)
		///		- and the Broker Listings picker (GetBrokerListingSlidesAsync, always the brokerage feed).
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="feedListings">The feed to build from, chosen by the caller.</param>
		/// <remarks>
		/// A persisted active slide is returned whatever the feed says:including when its listing has left the feed,
		/// and when the feed comes back empty.
		/// It is live on the website until the nightly sync removes it, so no list may pretend otherwise;
		/// and a user can only take a slide off the carousel if they can see it.
		/// Until 24 Sep the picker dropped both cases.
		/// </remarks>
		private async Task<IEnumerable<Slide>> BuildListingSlidesFromFeedAsync(int idAppUser, WebsiteStudio ws,
			List<ListingES> feedListings)
		{
			// 1. The slides actually on the carousel. Shown whatever the feed says.
			var dbListingSlides = await GetDbSlidesWithMappingAsync(idAppUser, SlideType.listing.ToString(), ws);

			// all listings slides from DB should be active, but we should double-check
			var dbActiveListingSlides = dbListingSlides.Where(slide => slide.IsActive()).ToList();

			// if there are no listings in the current feed, return just the DB ones
			if (!feedListings.Any())
			{
				return dbActiveListingSlides;
			}

			// 2. Feed listings not on the carousel yet become candidates: inactive, synthetic id.
			var feedListingSlides = SlideHelper.ProcessListingSlidesFromFeed(
				Mapper.Map<List<Slide>>(feedListings)).ToList();
			var candidateSlides = feedListingSlides.UniqueSlides(dbActiveListingSlides);

			return dbActiveListingSlides.CombineListingSlides(candidateSlides);
		}

		// ----------------------------------------------------------------------------------------
		// PRIVATE CORES - one implementation per operation; the studio decides the DAL
		// ----------------------------------------------------------------------------------------

		// ---- slides ----

		/// <summary>
		/// The OrderNo model, in one place. Only ACTIVE slides carry an OrderNo - contiguous 1..N per
		/// carousel, every type together; inactive slides carry 0. Activating a slide positions it by
		/// the carousel's display option (appended, or inserted at random with the later slides shifted
		/// by one); deactivating one zeroes it and closes the gap. Listing slides have no inactive
		/// state: activating creates the row from the feed, deactivating deletes it.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idSlide">One slide to act on: a persisted IdSlide or, when activating, a feed candidate's synthetic id. Null acts on the groups the flags select.</param>
		/// <param name="allSlides">True to act on every slide type; the three type flags are then ignored.</param>
		/// <param name="allListingSlides">True to act on the listing slides; when activating, every feed candidate with an image is created too.</param>
		/// <param name="allNeighborhoodSlides">True to act on the neighborhood slides.</param>
		/// <param name="allCustomSlides">True to act on the custom slides.</param>
		/// <param name="activateSlides">True to activate, false to deactivate.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <remarks>
		/// Replaces the stored-procedure toggle: usp_CRM_*MediaCarousel_SlidesActivation flips Active
		/// and knows nothing about OrderNo, so every activation ran the carousel out of sequence. All
		/// writes go through SaveSlides, one UPDATE batch and one INSERT batch at most.
		/// </remarks>
		private async Task<bool> SetSlidesActivationAsync(int idAppUser, int? idSlide, bool? allSlides,
			bool allListingSlides, bool allNeighborhoodSlides, bool allCustomSlides, bool activateSlides,
			WebsiteStudio ws)
		{
			var persisted = (await GetDbSlidesWithMappingAsync(idAppUser, null, ws))
				.Where(slide => slide.IdSlide > 0)
				.ToList();

			// Which persisted rows the request addresses, and - when activating - which listings
			// it addresses that exist only in the feed so far.
			var targets = new List<Slide>();
			var candidates = new List<Slide>();

			if (idSlide.HasValue)
			{
				var target = persisted.FirstOrDefault(slide => slide.IdSlide == idSlide.Value);
				if (target != null)
				{
					targets.Add(target);
				}
				else if (activateSlides)
				{
					// Not in the database: a feed listing with a synthetic id. Deactivating one is a
					// no-op - it is already not on the carousel.
					var candidate = (await GetListingSlidesFromFeedAsync(idAppUser, ws)).FirstOrDefault(
						slide => slide.IdSlide == idSlide.Value && slide.IsSynthetic());
					if (candidate == null)
					{
						return false;
					}

					candidates.Add(candidate);
				}
				else
				{
					return true;
				}
			}
			else
			{
				var wantListings = allSlides == true || allListingSlides;
				var wantNeighborhoods = allSlides == true || allNeighborhoodSlides;
				var wantCustom = allSlides == true || allCustomSlides;

				targets.AddRange(persisted.Where(slide =>
					(wantListings && slide.IsListing())
					|| (wantNeighborhoods && slide.IsNeighborhood())
					|| (wantCustom && slide.IsCustom())));

				if (activateSlides && wantListings)
				{
					// Bulk activation leaves image-less listings out: a blank panel is a deliberate
					// single-click choice, not something to sweep in with everything else.
					candidates.AddRange((await GetListingSlidesFromFeedAsync(idAppUser, ws))
						.Where(slide => slide.IsSynthetic())
						.Where(slide => !string.IsNullOrWhiteSpace(slide.ImageUrl)));
				}
			}

			return activateSlides
				? await ActivateSlidesAsync(idAppUser, ws, persisted, targets, candidates)
				: await DeactivateSlidesAsync(idAppUser, ws, persisted, targets);
		}

		/// <summary>
		/// Activation: persisted targets that are inactive become active and get a position; feed
		/// candidates become new active rows. Both are positioned by the same strategy in one pass, so
		/// a bulk activation lands as one contiguous block, not one insert per slide.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="persisted">Every persisted slide on the carousel, read once by the caller.</param>
		/// <param name="targets">The persisted slides the request addresses; the inactive ones are activated.</param>
		/// <param name="candidates">Feed listings not on the carousel yet; each becomes a new active row.</param>
		private async Task<bool> ActivateSlidesAsync(int idAppUser, WebsiteStudio ws, List<Slide> persisted,
			List<Slide> targets, List<Slide> candidates)
		{
			var toActivate = targets.Where(slide => !slide.IsActive()).ToList();
			if (!toActivate.Any() && !candidates.Any())
			{
				return true;
			}

			var slideOrigin = await ResolveSlideOriginAsync(idAppUser, ws);
			foreach (var candidate in candidates)
			{
				candidate.IdSlide = 0;
				candidate.Type = SlideType.listing.ToString();
				candidate.Active = SlideActiveFlag.Active;
				candidate.SlideOrigin = slideOrigin;
			}

			foreach (var slide in toActivate)
			{
				slide.Active = SlideActiveFlag.Active;
			}

			// Position everything being activated - re-activated rows and new rows - against the
			// currently active slides. Re-activated rows are saved with the shifted ones (one UPDATE
			// batch); candidates go in as the INSERT batch.
			var activeSlides = persisted.Where(slide => slide.IsActive()).OrderBy(slide => slide.OrderNo).ToList();
			var displayOption = await GetDisplayOptionAsync(idAppUser, ws);
			var strategy = SlideInsertionStrategyFactory.Create(displayOption?.UseMediaInRandomOrder ?? false);

			var positioned = toActivate.Concat(candidates).ToList();
			var shifted = strategy.AssignOrderNo(activeSlides, positioned);

			var updates = shifted.Where(slide => slide.IdSlide > 0).Union(toActivate).ToList();
			if (updates.Any() && !await SaveSlidesAsync(idAppUser, updates, ws))
			{
				return false;
			}

			return !candidates.Any() || await SaveSlidesAsync(idAppUser, candidates, ws);
		}

		/// <summary>
		/// Deactivation: listing targets are deleted (a persisted listing slide is always active), other
		/// targets are zeroed, and the remaining active slides close ranks to a contiguous 1..N.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="persisted">Every persisted slide on the carousel, read once by the caller.</param>
		/// <param name="targets">The persisted slides the request addresses: listing slides are deleted, the others zeroed.</param>
		private async Task<bool> DeactivateSlidesAsync(int idAppUser, WebsiteStudio ws, List<Slide> persisted,
			List<Slide> targets)
		{
			var listingTargets = targets.Where(
					slide => slide.Type == SlideType.listing.ToString())
				.ToList();

			var otherTargets = targets.Where(
					slide => slide.Type != SlideType.listing.ToString()
					         && slide.IsActive())
				.ToList();

			if (listingTargets.Any())
			{
				var deleted = await BulkDeleteSlidesAsync(idAppUser,
					listingTargets.Select(slide => slide.IdSlide), ws);
				if (deleted <= 0)
				{
					return false;
				}
			}

			foreach (var slide in otherTargets)
			{
				slide.Active = SlideActiveFlag.Inactive;
				slide.OrderNo = 0;
			}

			// Close the gaps among what stays active, then write zeroed and renumbered rows together.
			var remainingActive = persisted.Where(slide => slide.IsActive())
				.Where(slide => !targets.Contains(slide))
				.ToList();
			var renumbered = SlideOrdering.Normalise(remainingActive);

			var updates = otherTargets.Union(renumbered).ToList();
			return !updates.Any() || await SaveSlidesAsync(idAppUser, updates, ws);
		}

		/// <summary>
		/// Reorder: "make this slide number N" among the ACTIVE slides. Reads the carousel from the
		/// database - never the screen list, which for listing slides includes feed candidates that are
		/// not rows yet. An inactive slide has no position and cannot be reordered.
		/// </summary>
		/// <param name="user">The logged-in user whose carousel is reordered.</param>
		/// <param name="idSlide">The persisted, active slide to move.</param>
		/// <param name="newOrderNo">The OrderNo the slide should have, 1-based - not a zero-based position.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private async Task<bool> ReorderSlidesAsync(ApplicationUser user, int idSlide, int newOrderNo, WebsiteStudio ws)
		{
			var activeSlides = (await GetDbSlidesWithMappingAsync(user.IdAppUser, null, ws))
				.Where(slide => slide.IdSlide > 0 && slide.IsActive())
				.OrderBy(slide => slide.OrderNo)
				.ToList();

			var reorderedSlide = activeSlides.FirstOrDefault(slide => slide.IdSlide == idSlide);
			if (reorderedSlide == null || newOrderNo < 1 || newOrderNo > activeSlides.Count)
			{
				return false;
			}

			// Already there is a success, not a change.
			if (activeSlides.IndexOf(reorderedSlide) == newOrderNo - 1)
			{
				return true;
			}

			activeSlides.Remove(reorderedSlide);
			activeSlides.Insert(newOrderNo - 1, reorderedSlide);

			var changed = new List<Slide>();
			for (var index = 0; index < activeSlides.Count; index++)
			{
				if (activeSlides[index].OrderNo != index + 1)
				{
					activeSlides[index].OrderNo = index + 1;
					changed.Add(activeSlides[index]);
				}
			}

			return !changed.Any() || await SaveSlidesAsync(user.IdAppUser, changed, ws);
		}

		/// <summary>
		/// Adds new slides to a carousel: positions them among the active slides by the display option,
		/// saves any active slide that shifted (UPDATE batch), then saves the new slides (INSERT batch).
		/// Every path that creates slides - activation, the picker, the feed check, the nightly sync -
		/// goes through here, so they cannot disagree about where a slide lands.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="existingSlides">The carousel's persisted slides, read by the caller; the active ones decide the positions.</param>
		/// <param name="newSlides">The slides to add, with IdSlide 0; they get their OrderNo here.</param>
		private async Task<bool> InsertSlidesAsync(int idAppUser, WebsiteStudio ws, List<Slide> existingSlides,
			List<Slide> newSlides)
		{
			if (!newSlides.Any())
			{
				return true;
			}

			var displayOption = await GetDisplayOptionAsync(idAppUser, ws);
			var strategy = SlideInsertionStrategyFactory.Create(displayOption?.UseMediaInRandomOrder ?? false);

			var activeSlides = existingSlides
				.Where(slide => slide.IdSlide > 0 && slide.IsActive())
				.OrderBy(slide => slide.OrderNo)
				.ToList();

			var shifted = strategy.AssignOrderNo(activeSlides, newSlides)
				.Where(slide => slide.IdSlide > 0)
				.ToList();
			if (shifted.Any() && !await SaveSlidesAsync(idAppUser, shifted, ws))
			{
				return false;
			}

			return await SaveSlidesAsync(idAppUser, newSlides, ws);
		}

		/// <summary>
		/// Re-establishes the OrderNo model on a carousel after rows were deleted: active slides 1..N,
		/// inactive slides 0. Saves only what changed. The delete procedures renumber too; this keeps a
		/// carousel right even where they have not yet been updated to leave inactive rows at 0.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private async Task NormalizeOrderNoAsync(int idAppUser, WebsiteStudio ws)
		{
			var persisted = (await GetDbSlidesWithMappingAsync(idAppUser, null, ws))
				.Where(slide => slide.IdSlide > 0)
				.ToList();

			var changed = SlideOrdering.Normalise(persisted.Where(slide => slide.IsActive()).ToList()).ToList();
			foreach (var slide in persisted.Where(slide => !slide.IsActive() && slide.OrderNo != 0))
			{
				slide.OrderNo = 0;
				changed.Add(slide);
			}

			if (changed.Any())
			{
				await SaveSlidesAsync(idAppUser, changed, ws);
			}
		}

		/// <summary>
		/// The origin stamped on a listing slide the user picks: the carousel's listing source says
		/// which feed it came from. A default-agent template reads BrokerListings by default, so its
		/// slides are marked as brokerage picks without anyone passing a flag.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private async Task<string> ResolveSlideOriginAsync(int idAppUser, WebsiteStudio ws)
		{
			var listingSource = await GetListingSourceAsync(idAppUser, ws);
			return ListingSource.IsBrokerListings(listingSource)
				? SlideOrigin.BrokerSelected
				: SlideOrigin.AgentSelected;
		}

		/// <summary>
		/// Get the slides for Broker's Media Carousel
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="type">the parameter send from UI</param>
		/// <returns>The carousel's slides: listing slides from the feed merged with what is saved, other types from the database.</returns>
		private async Task<IEnumerable<Slide>> GetBrokerSlidesAsync(int idAppUser, string type = null)
		{
			// if the user preselected listing slides only
			if (type == SlideType.listing.ToString())
			{
				return await GetListingSlidesFromFeedAsync(idAppUser, WebsiteStudio.BrokerWebsite);
			}

			// if the user preselected any other type, get them directly from DB (this was the old functionality)
			var dbSlides = await GetDbSlidesWithMappingAsync(idAppUser, type, WebsiteStudio.BrokerWebsite);
			if (!string.IsNullOrWhiteSpace(type))
			{
				return dbSlides;
			}

			// if the type is null, from the slides from the DB, remove all listing slides
			var nonListingSlides = dbSlides.Where(s => s.Type != SlideType.listing.ToString()).ToList();

			// get the listing slides from the new functionality, and
			var listingSlides = (await GetListingSlidesFromFeedAsync(idAppUser, WebsiteStudio.BrokerWebsite)).ToList();

			// merge it with the rest of the slides.
			return nonListingSlides.Concat(listingSlides);
		}

		/// <summary>
		/// Deletes one slide. The stored procedure renumbers the remaining active slides.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idSlide">The persisted slide to delete.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when a row was deleted.</returns>
		private async Task<bool> DeleteSlideAsync(int idAppUser, int idSlide, WebsiteStudio ws)
		{
			// TODO: CLM-16486
			// on deleteSlide action you should make sure you delete image when type === "custom".
			// the image was generated on the FE using "/serviceProxy/awsService/uploadpublicmulti" and send the "imageUrl".
			return await WebsiteStudioDAL(ws).DeleteSlideAsync(idAppUser, idSlide) > 0;
		}

		/// <summary>
		/// Bulk delete through the studio's DeleteSlides procedure. Returns the real deleted count.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idSlides">The slides to delete.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private async Task<int> BulkDeleteSlidesAsync(int idAppUser, IEnumerable<int> idSlides, WebsiteStudio ws)
			=> await WebsiteStudioDAL(ws).DeleteSlidesAsync(idAppUser, idSlides);

		// ---- auto-activate and feed check ----

		/// <summary>
		/// Whether new feed listings are put on the carousel automatically.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		private async Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser, WebsiteStudio ws)
			=> await WebsiteStudioDAL(ws).GetAutoActivateNewListingSlidesAsync(idAppUser);

		/// <summary>
		/// Stores whether new feed listings are put on the carousel automatically.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="autoActivate">True to put new feed listings on the carousel automatically.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the setting was saved.</returns>
		private async Task<bool> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate,
			WebsiteStudio ws)
			=> await WebsiteStudioDAL(ws).SetAutoActivateNewListingSlidesAsync(idAppUser, autoActivate) > 0;

		/// <summary>
		/// The UI-triggered feed check: listings that appeared in the feed since the last snapshot are
		/// put on the carousel as active slides, and the feed is written back as today's snapshot.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <remarks>
		/// This is the same job the nightly sync does, on the same snapshot rows, so the two cooperate:
		/// whichever runs first handles the new listings and the other finds nothing to do. The
		/// snapshot is keyed by studio - the flag passed to the snapshot DAL must match the carousel
		/// being checked, or a check in one studio corrupts the other's baseline.
		///
		/// Returns true when the check completed, whether or not anything was created; false only
		/// when it could not run.
		/// </remarks>
		private async Task<bool> CheckNewFeedListingsAsync(int idAppUser, WebsiteStudio ws)
		{
			// 1. Nothing to do unless the carousel wants new listings automatically.
			if (!await GetAutoActivateNewListingSlidesAsync(idAppUser, ws))
			{
				return true;
			}

			var isAgentSnapshot = ws == WebsiteStudio.AgentWebsite;

			// 1b. A brokerage-sourced carousel is curated by hand from the picker; new listings are
			//     not pushed onto it - the same rule the nightly sync follows.
			var listingSource = await GetListingSourceAsync(idAppUser, ws);
			if (ListingSource.IsBrokerListings(listingSource))
			{
				return true;
			}

			// 2. The baseline: the last snapshot for this carousel.
			var previousIds = (await _feedSnapshotDAL.GetLatestSnapshotAsync(idAppUser, isAgentSnapshot)
			                   ?? Enumerable.Empty<string>())
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			// 3. The feed as it is now, for the logged-in user - an agent's own listings, or the
			//    brokerage's for a broker (in either studio).
			var feedListings = (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();
			var currentIds = feedListings
				.Select(listing => listing.IdListing)
				.Where(idListing => !string.IsNullOrWhiteSpace(idListing))
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			// 4. What is new since the baseline.
			var newIds = currentIds.Except(previousIds).ToHashSet(StringComparer.OrdinalIgnoreCase);
			if (newIds.Any())
			{
				// 5. Created active and positioned by the display option - listing slides have no
				//    inactive state, so there is no save-then-activate round trip.
				var newSlides = Mapper.Map<List<Slide>>(feedListings.Where(
						listing => newIds.Contains(listing.IdListing))
					.ToList());
				foreach (var slide in newSlides)
				{
					slide.IdSlide = 0;
					slide.Type = SlideType.listing.ToString();
					slide.Active = SlideActiveFlag.Active;
					slide.SlideOrigin = SlideOrigin.AutoActivated;
				}

				var existingSlides = (await GetDbSlidesWithMappingAsync(idAppUser, null, ws)).ToList();
				if (!await InsertSlidesAsync(idAppUser, ws, existingSlides, newSlides))
				{
					return false;
				}
			}

			// 6. Today's feed becomes the baseline for the next check - and for the nightly sync.
			await _feedSnapshotDAL.SaveSnapshotAsync(idAppUser, isAgentSnapshot, DateTime.UtcNow.Date, currentIds);

			return true;
		}

		/// <summary>
		/// Whether the "new listings were added" flag is raised.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the flag is raised.</returns>
		private async Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser, WebsiteStudio ws)
			=> await WebsiteStudioDAL(ws).GetHasNewListingsBeenAddedAsync(idAppUser);

		/// <summary>
		/// Raises or clears the "new listings were added" flag.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="status">True to raise the flag, false to clear it.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the flag was saved.</returns>
		private async Task<bool> SetHasNewListingsBeenAddedAsync(int idAppUser, bool status, WebsiteStudio ws)
			=> await WebsiteStudioDAL(ws).SetHasNewListingsBeenAddedAsync(idAppUser, status) > 0;

		// ---- display option ----

		/// <summary>
		/// A carousel's display options, with the defaults when none are stored.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>The stored options, or a new DisplayOption with the defaults; never null.</returns>
		private async Task<DisplayOption> GetDisplayOptionAsync(int idAppUser, WebsiteStudio ws)
		{
			var result = await WebsiteStudioDAL(ws).GetDisplayOptionAsync(idAppUser);
			var savedDisplayOption = Mapper.Map<DisplayOption>(result);

			var currentDisplayOption = new DisplayOption();

			// No stored options at all. Agents with slides but no display option row are real - the agent stored procedure
			// returns nothing for them, and the broker one falls back to the IdWebsite = 0 defaults row while
			// the agent one has no equivalent. Returning the defaults matches what the broker side does and
			// keeps every caller working; dereferencing null here is what threw for getSlides and getListingSource.
			if (savedDisplayOption == null)
			{
				return currentDisplayOption;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.ActiveMedia))
			{
				currentDisplayOption.ActiveMedia = savedDisplayOption.ActiveMedia;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.Listing))
			{
				currentDisplayOption.Listing = savedDisplayOption.Listing;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.Neighborhood))
			{
				currentDisplayOption.Neighborhood = savedDisplayOption.Neighborhood;
			}

			if (!string.IsNullOrWhiteSpace(savedDisplayOption.Custom))
			{
				currentDisplayOption.Custom = savedDisplayOption.Custom;
			}

			if (savedDisplayOption.AutoActivate.HasValue)
			{
				currentDisplayOption.AutoActivate = savedDisplayOption.AutoActivate;
			}

			if (savedDisplayOption.AutoUpdateListings.HasValue)
			{
				currentDisplayOption.AutoUpdateListings = savedDisplayOption.AutoUpdateListings;
			}

			if (savedDisplayOption.UseMediaInRandomOrder.HasValue)
			{
				currentDisplayOption.UseMediaInRandomOrder = savedDisplayOption.UseMediaInRandomOrder;
			}

			// This method rebuilds the object rather than returning what was read, so every property has to be copied explicitly.
			// ListingSource was added to the entity and not to this list, so the stored value never reached the caller.
			// getListingSource always answered with the constructor default while the database held something else.
			if (!string.IsNullOrWhiteSpace(savedDisplayOption.ListingSource))
			{
				currentDisplayOption.ListingSource = savedDisplayOption.ListingSource;
			}

			return currentDisplayOption;
		}

		/// <summary>
		/// Saves a carousel's display options exactly as given, listing source included.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="displayOption">The options to save, as a whole object.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the options were saved.</returns>
		private async Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption, WebsiteStudio ws)
		{
			var displayOptionInfo = Mapper.Map<DisplayOptionInfo>(displayOption);
			return await WebsiteStudioDAL(ws).SetDisplayOptionAsync(idAppUser, displayOptionInfo) > 0;
		}

		// ---- slide settings ----

		/// <summary>
		/// The saved slide settings of one listing on the carousel.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idListing">The listing whose slide settings to read.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>The listing's slides as stored; empty when it has none.</returns>
		private async Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing,
			WebsiteStudio ws)
		{
			var slideInfos = await WebsiteStudioDAL(ws).GetListingSlideSettingsAsync(idAppUser, idListing);
			return Mapper.Map<List<Slide>>(slideInfos);
		}

		/// <summary>
		/// Creates or updates one slide through the slide-settings procedure.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="slide">The slide to save; IdSlide 0 creates a new custom or neighborhood slide. A listing slide must already be on the carousel.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>The IdSlide of the saved slide, as the procedure returns it; 0, without a save, for a listing slide that is not on the carousel.</returns>
		/// <remarks>
		/// A listing slide is a row only while it is on the carousel - activating creates it,
		/// deactivating deletes it. The form can edit such a row but cannot create one: the procedure
		/// would insert an inactive listing row with no position and no origin. Putting a listing on
		/// the carousel is the activation actions' job.
		/// </remarks>
		private async Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide, WebsiteStudio ws)
			=> slide.IsListing() && !await IsListingSlideOnCarouselAsync(idAppUser, slide.IdSlide, ws)
				? 0
				: (await WebsiteStudioDAL(ws)
					.SetSlideSettingsAsync(idAppUser, Mapper.Map<SlideInfo>(slide)))
				.FirstOrDefault();

		/// <summary>
		/// Whether a listing slide is on the carousel: a stored listing row with this IdSlide.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idSlide">The IdSlide the form sent. 0 and a feed listing's stand-in id are never rows.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the carousel has a listing slide with this IdSlide.</returns>
		private async Task<bool> IsListingSlideOnCarouselAsync(int idAppUser, int idSlide, WebsiteStudio ws)
			=> idSlide > 0 && (await GetDbSlidesAsync(idAppUser, SlideType.listing.ToString(), ws))
				.Any(slideInfo => slideInfo.IdSlide == idSlide);

		// ---- video ----

		/// <summary>
		/// The regions that location videos can be chosen from.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>The regions.</returns>
		private async Task<IEnumerable<Location>> GetVideoLocationsAsync(int idAppUser, WebsiteStudio ws)
		{
			var result = await WebsiteStudioDAL(ws).GetVideoLocationsAsync(idAppUser);
			return Mapper.Map<List<Location>>(result);
		}

		/// <summary>
		/// The location videos available for one region, as slides to choose from.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="idRegion">The region to list videos for.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>The region's videos, as slides.</returns>
		private async Task<IEnumerable<Slide>> GetVideosByLocationAsync(int idAppUser, int idRegion, WebsiteStudio ws)
		{
			var result = await WebsiteStudioDAL(ws).GetVideosByLocationAsync(idAppUser, idRegion);
			return Mapper.Map<List<Slide>>(result);
		}

		// ---- carousel initialization at first open ----

		/// <summary>
		/// Seeds an agent website's neighborhood slides from Affinity, once: only when the request
		/// covers neighborhoods, an Admin API is available, none are in the database yet, the website
		/// has never been published, and the user is an agent - a default-agent template has no
		/// neighborhoods of its own. Listing slides are no longer seeded; they come from the feed.
		/// </summary>
		/// <param name="user">The logged-in user; only an agent is ever seeded.</param>
		/// <param name="adminApiUrl">The Admin API base URL; null skips seeding.</param>
		/// <param name="type">The slide type the caller asked for; seeding runs only for null or neighborhood.</param>
		/// <param name="dbSlides">The carousel's persisted slides, read by the caller.</param>
		/// <returns>True when slides were written and the caller should re-read the carousel.</returns>
		private async Task<bool> InitializeNeighborhoodSlidesAsync(ApplicationUser user, string adminApiUrl,
			string type, List<Slide> dbSlides)
		{
			var coversNeighborhoods = type == null || type == SlideType.neighborhood.ToString();
			if (!coversNeighborhoods
			    || adminApiUrl == null
			    || !user.IsAgent
			    || dbSlides.ContainsSlideType(SlideType.neighborhood))
			{
				return false;
			}

			// Only a website that was never published gets seeded; a published one is the owner's.
			var lastPublishDate = await _websiteManagementDAL.GetLastPublishDate(user.IdAppUser, isAgent: true);
			if (lastPublishDate != null)
			{
				return false;
			}

			return await InitNeighborhoodSlidesAsync(user, adminApiUrl, WebsiteStudio.AgentWebsite);
		}

		/// <summary>
		/// Writes the agent's neighborhood slides from Affinity - inactive, with OrderNo 0, so the
		/// agent decides which go on the carousel.
		/// </summary>
		/// <param name="user">The agent whose carousel is seeded; their current context identifies the Affinity account.</param>
		/// <param name="adminApiUrl">The Admin API base URL.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when slides were written; false when Affinity had no neighborhoods.</returns>
		private async Task<bool> InitNeighborhoodSlidesAsync(ApplicationUser user, string adminApiUrl, WebsiteStudio ws)
		{
			var affinitySlides = (await _adminToolBL.GetPremiumAgentWebsiteFromAffinityAsync(
					adminApiUrl, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAgent))
				?.slides;
			if (affinitySlides == null)
			{
				return false;
			}

			var neighborhoodAffinitySlides = affinitySlides.Where(i => i.IsNeighborhood);
			if (!neighborhoodAffinitySlides.Any())
			{
				return false;
			}

			var slides = Mapper.Map<IEnumerable<Slide>>(neighborhoodAffinitySlides).ToList();

			foreach (var slide in slides)
			{
				slide.Type = SlideType.neighborhood.ToString();
				// Seeded inactive, and an inactive slide has no position.
				slide.Active = SlideActiveFlag.Inactive;
				slide.OrderNo = 0;
			}

			return await SaveSlidesAsync(user.IdAppUser, slides, ws);
		}

		// ---- database access ----

		/// <summary>
		/// A carousel's persisted slides as stored, optionally of one type.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="type">The slide type to read; null reads every type.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="readOnly">True for a read that is not a person opening the website - the nightly sync.
		/// The broker studio then does not mark the brokerage's trial as visited.</param>
		/// <returns>The stored rows.</returns>
		private async Task<IEnumerable<SlideInfo>> GetDbSlidesAsync(int idAppUser, string type, WebsiteStudio ws,
			bool readOnly = false)
			=> readOnly
				? await WebsiteStudioDAL(ws).GetSlidesReadOnlyAsync(idAppUser, type)
				: await WebsiteStudioDAL(ws).GetSlidesAsync(idAppUser, type);

		/// <summary>
		/// A carousel's persisted slides mapped to Slide, optionally of one type.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="type">The slide type to read; null reads every type.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <param name="readOnly">True for a read that is not a person opening the website - the
		/// nightly sync. The broker studio then does not mark the brokerage's trial as visited.</param>
		/// <returns>The mapped slides; empty when there are none.</returns>
		private async Task<IEnumerable<Slide>> GetDbSlidesWithMappingAsync(int idAppUser, string type, WebsiteStudio ws,
			bool readOnly = false)
			=> await GetDbSlidesAsync(idAppUser, type, ws, readOnly) is var slides && slides.Any()
				? Mapper.Map<IEnumerable<Slide>>(slides)
				: Enumerable.Empty<Slide>();

		/// <summary>
		/// Saves one slide through the SaveSlides procedure.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="slide">The slide to save; IdSlide 0 inserts it, otherwise it is updated.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the procedure saved it.</returns>
		private async Task<bool> SaveSlidesAsync(int idAppUser, Slide slide, WebsiteStudio ws)
			=> await SaveSlidesAsync(idAppUser, new List<Slide> { slide }, ws);

		/// <summary>
		/// Saves a batch through the SaveSlides procedure. The procedure treats a batch as all
		/// inserts or all updates, depending on whether any row carries an IdSlide, so a batch must
		/// not mix the two.
		/// </summary>
		/// <param name="idAppUser">the logged-in user</param>
		/// <param name="slides">The slides to save: all new (IdSlide 0), or all existing.</param>
		/// <param name="ws">Which website studio the carousel lives in.</param>
		/// <returns>True when the procedure saved rows.</returns>
		private async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides, WebsiteStudio ws)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);

			return await WebsiteStudioDAL(ws).SaveSlidesAsync(idAppUser, slidesInfo) > 0;
		}
	}
}
