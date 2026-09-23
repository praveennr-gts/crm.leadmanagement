using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for MediaCarouselHandler
	/// </summary>
	public class MediaCarouselHandler : AjaxHandler, IReadOnlySessionState
	{
		// ---- Agent website: the agent's own carousel. For a BROKER these reach the brokerage's
		//      DEFAULT AGENT carousel - the template new agents are created from. The stored
		//      procedures route a broker id there; nothing here decides it. ----
		private const string GetAgentWebsiteSlides = "getAgentWebsiteSlides";
		private const string ActivateAgentWebsiteSlides = "activateAgentWebsiteSlides";
		private const string DeactivateAgentWebsiteSlides = "deactivateAgentWebsiteSlides";
		private const string DeleteAgentWebsiteSlide = "deleteAgentWebsiteSlide";
		private const string ReorderAgentWebsiteSlides = "reorderAgentWebsiteSlides";

		private const string GetListingSource = "getListingSource";
		private const string SetListingSource = "setListingSource";
		private const string GetBrokerListingSlides = "getBrokerListingSlides";
		private const string ActivateBrokerListingSlide = "activateBrokerListingSlide";
		private const string DeactivateBrokerListingSlide = "deactivateBrokerListingSlide";

		private const string GetAgentWebsiteDisplayOption = "getAgentWebsiteDisplayOption";
		private const string SetAgentWebsiteDisplayOption = "setAgentWebsiteDisplayOption";

		private const string GetAgentWebsiteSlideSettings = "getAgentWebsiteSlideSettings";
		private const string SetAgentWebsiteSlideSettings = "setAgentWebsiteSlideSettings";
		private const string GetAgentWebsiteVideoLocations = "getAgentWebsiteVideoLocations";
		private const string GetAgentWebsiteVideosByLocation = "getAgentWebsiteVideosByLocation";

		#region NOT USED ON FE - 21st SEPTEMBER 2026

		private const string SetAgentWebsiteImageSettings = "setAgentWebsiteImageSettings";
		private const string SetAgentWebsiteVideoSettings = "setAgentWebsiteVideoSettings";

		private const string GetAgentWebsiteAutoActivateNewListingSlides = "getAgentWebsiteAutoActivateNewListingSlides";
		private const string SetAgentWebsiteAutoActivateNewListingSlides = "setAgentWebsiteAutoActivateNewListingSlides";
		private const string EnableAgentWebsiteAutoActivateNewListingSlides = "enableAgentWebsiteAutoActivateNewListingSlides";
		private const string DisableAgentWebsiteAutoActivateNewListingSlides = "disableAgentWebsiteAutoActivateNewListingSlides";

		private const string CheckAgentWebsiteNewFeedListings = "checkAgentWebsiteNewFeedListings";
		private const string GetAgentWebsiteHasNewListingsBeenAdded = "getAgentWebsiteHasNewListingsBeenAdded";
		private const string SetAgentWebsiteHasNewListingsBeenAdded = "setAgentWebsiteHasNewListingsBeenAdded";

		#endregion NOT USED ON FE - 21st SEPTEMBER 2026

		// ---- Broker website: the brokerage's own carousel. Brokers only. ----
		private const string GetBrokerWebsiteSlides = "getBrokerWebsiteSlides";
		private const string ActivateBrokerWebsiteSlides = "activateBrokerWebsiteSlides";
		private const string DeactivateBrokerWebsiteSlides = "deactivateBrokerWebsiteSlides";
		private const string DeleteBrokerWebsiteSlide = "deleteBrokerWebsiteSlide";
		private const string ReorderBrokerWebsiteSlides = "reorderBrokerWebsiteSlides";

		private const string GetBrokerWebsiteDisplayOption = "getBrokerWebsiteDisplayOption";
		private const string SetBrokerWebsiteDisplayOption = "setBrokerWebsiteDisplayOption";

		private const string GetBrokerWebsiteSlideSettings = "getBrokerWebsiteSlideSettings";
		private const string SetBrokerWebsiteSlideSettings = "setBrokerWebsiteSlideSettings";
		private const string GetBrokerWebsiteVideoLocations = "getBrokerWebsiteVideoLocations";
		private const string GetBrokerWebsiteVideosByLocation = "getBrokerWebsiteVideosByLocation";

		#region NOT USED ON FE - 21st SEPTEMBER 2026

		private const string SetBrokerWebsiteImageSettings = "setBrokerWebsiteImageSettings";
		private const string SetBrokerWebsiteVideoSettings = "setBrokerWebsiteVideoSettings";

		private const string GetBrokerWebsiteAutoActivateNewListingSlides = "getBrokerWebsiteAutoActivateNewListingSlides";
		private const string SetBrokerWebsiteAutoActivateNewListingSlides = "setBrokerWebsiteAutoActivateNewListingSlides";
		private const string EnableBrokerWebsiteAutoActivateNewListingSlides = "enableBrokerWebsiteAutoActivateNewListingSlides";
		private const string DisableBrokerWebsiteAutoActivateNewListingSlides = "disableBrokerWebsiteAutoActivateNewListingSlides";

		private const string CheckBrokerWebsiteNewFeedListings = "checkBrokerWebsiteNewFeedListings";
		private const string GetBrokerWebsiteHasNewListingsBeenAdded = "getBrokerWebsiteHasNewListingsBeenAdded";
		private const string SetBrokerWebsiteHasNewListingsBeenAdded = "setBrokerWebsiteHasNewListingsBeenAdded";

		#endregion NOT USED ON FE - 21st SEPTEMBER 2026

		/// <summary>
		/// STUDIO: every action that works in the broker website studio. USER TYPE decides who may
		/// use them - brokers only - and that is checked once, at the top of GetActionResult.
		/// </summary>
		private static readonly HashSet<string> BrokerWebsiteStudioActions = new HashSet<string>(StringComparer.Ordinal)
		{
			GetBrokerWebsiteSlides,
			ActivateBrokerWebsiteSlides,
			DeactivateBrokerWebsiteSlides,
			DeleteBrokerWebsiteSlide,
			ReorderBrokerWebsiteSlides,

			GetBrokerWebsiteDisplayOption,
			SetBrokerWebsiteDisplayOption,

			GetBrokerWebsiteSlideSettings,
			SetBrokerWebsiteSlideSettings,
			GetBrokerWebsiteVideoLocations,
			GetBrokerWebsiteVideosByLocation,

			// NOT USED ON FE - 21st SEPTEMBER 2026
			SetBrokerWebsiteImageSettings,
			SetBrokerWebsiteVideoSettings,
			GetBrokerWebsiteAutoActivateNewListingSlides,
			SetBrokerWebsiteAutoActivateNewListingSlides,
			EnableBrokerWebsiteAutoActivateNewListingSlides,
			DisableBrokerWebsiteAutoActivateNewListingSlides,
			CheckBrokerWebsiteNewFeedListings,
			GetBrokerWebsiteHasNewListingsBeenAdded,
			SetBrokerWebsiteHasNewListingsBeenAdded
		};

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IMediaCarouselBL MediaCarouselBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			// USER TYPE gate, in one place. An agent's context resolves to their brokerage's IdWebsite,
			// so without this an agent in the broker website studio would reach the brokerage's own
			// carousel. The business layer refuses too; this one carries the message.
			if (BrokerWebsiteStudioActions.Contains(action) && user.IsAgent)
			{
				return BrokerUserRequired(action, user);
			}

			switch (action)
			{
				/*
				 * 3.1
				 * action: "getAgentWebsiteSlides" //should return Listings and Custom and Neighborhood
				 *
				 * "response": {
				 *		"useMediaInRandomOrder" : false,
				 *		"autoUpdateListings" : true,
				 *		"autoActivate": boolean,     // true or false
				 *		"displayOption": {
				 *			"activeMedia": string    // "all" || "neighborhood" || "listing" || "custom"
				 *			"listing": string        // "all" || "active" || "inactive"
				 *			"neighborhood": string   // "all" || "active" || "inactive"
				 *			"custom": string         // "all" || "active" || "inactive"
				 *		},
				 *		slides: [{
				 *			"active": true,
				 *			"imageUrl": "http://lh.rdcpix.com/71f4c6278a461dea88c6b5c3aef6dfbcl-f4110089962r.jpg",
				 *			"id": 23,
				 *			"title": "843 W 13th Street,,Medford:3/$ 385,000",
				 *			"idListing": "680-l-2772330-lh-3yd-mreisme-1522321",
				 *			"type": "listing"
				 *		}, {
				 *			"active": true,
				 *			"clickThroughLink": "",
				 *			"imageUrl": "http://lh.rdcpix.com/71f4c6278a461dea88c6b5c3aef6dfbcl-f4110089962r.jpg",
				 *			"id": 66,
				 *			"title": "New Image",
				 *			"type": "custom"
				 *		}, {
				 *			"active": false,
				 *			"clickThroughLink: "www.yahoo.com",
				 *			"imageUrl": "http://lh.rdcpix.com/71f4c6278a461dea88c6b5c3aef6dfbcl-f4110089962r.jpg"
				 *			"id": 776,
				 *			"title": "New Video",
				 *			"type": "custom",
				 *			"videoUrl": "https://www.youtube.com/watch?v=9-14W5Q1sfk"
				 *		},{
				 *			"active": false,
				 *			"imageUrl": "http://lh.rdcpix.com/71f4c6278a461dea88c6b5c3aef6dfbcl-f4110089962r.jpg",
				 *			"id": 5654,
				 *			"title": "New Video",
				 *			"type: "neighborhood",
				 *			"videoUrl": "https://www.youtube.com/watch?v=9-14W5Q1sfk"
				 *		}]
				 * }
				 */
				case GetAgentWebsiteSlides:
				{
					var type = ActionParameters.GetStringOrNull("Type");

					var slides = await MediaCarouselBL.GetAgentWebsiteSlidesAsync(
						user, type, LeadManagementHelper.AdminAPIUrl);
					var displayOption = await MediaCarouselBL.GetAgentWebsiteDisplayOptionAsync(user);
					var carousel = new MediaCarousel(slides, displayOption);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { carousel }
					};
				}

				/*
				 * 3.3
				 * action: "activateAgentWebsiteSlides"
				 * params: {
				 *		"id": null,
				 *		"listings": true,
				 *		"neighborhoods": false,
				 *		"custom": false
				 * }
				 */
				case ActivateAgentWebsiteSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.ActivateAgentWebsiteSlidesAsync(user, id, null,
						listings, neighborhoods, custom, true);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides activation was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 3.2
				 * action: "deactivateAgentWebsiteSlides"
				 * params: {
				 * 		"id": 434, // number or null
				 *		"all": false,
				 *		"listings": false,
				 *		"neighborhoods": false,
				 *		"custom": false
				 * }
				 */
				case DeactivateAgentWebsiteSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var all = ActionParameters.GetBoolOrNull("All");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.ActivateAgentWebsiteSlidesAsync(user, id, all,
						listings, neighborhoods, custom, false);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides deactivation was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 3.6
				 * action: "deleteAgentWebsiteSlide"
				 * params: {
				 *		"id": 3442
				 * }
				 */
				case DeleteAgentWebsiteSlide:
				{
					var id = ActionParameters.GetInt("Id");

					var response = await MediaCarouselBL.DeleteAgentWebsiteSlideAsync(user, id);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide couldn't be deleted. Please try again or contact support."
					};
				}

				/*
				 * 3.4
				 * action: "reorderAgentWebsiteSlides"
				 * params: {
				 *		"id": 433,
				 *		"index": 4 // the OrderNo the slide should have, 1-based - not a zero-based position
				 * }
				 */
				case ReorderAgentWebsiteSlides:
				{
					var id = ActionParameters.GetInt("Id");
					var index = ActionParameters.GetInt("Index");

					var response = await MediaCarouselBL.ReorderAgentWebsiteSlidesAsync(user, id, index);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides reordering was unsuccessful! Please try again or contact support."
					};
				}

					
				/*
				 * action: "getListingSource"
				 *
				 * Which set of listings the carousel is built from.
				 *
				 * "response": {
				 *		"listingSource": "AgentListings" | "BrokerListings"
				 * }
				 */
				case GetListingSource:
				{
					var listingSource =
						await MediaCarouselBL.GetListingSourceAsync(user.IdAppUser, PickerWebsiteStudio(user));

					return new ProcessActionResult
					{
						Status = true,
						Data = new { listingSource }
					};
				}

				/*
				 * action: "setListingSource"
				 * params: {
				 *		"listingSource": "AgentListings" | "BrokerListings"
				 * }
				 *
				 * ! Switching the source REPLACES the slide set: the listing slides belonging
				 * to the previous source are deleted. Other slide types are untouched. Confirm
				 * with the agent before calling this when the carousel already has slides.
				 *
				 * Setting the source it is already on does nothing and returns success, so a
				 * repeated call cannot wipe a carousel by accident.
				 */
				case SetListingSource:
				{
					var listingSource = ActionParameters.GetString("ListingSource");
					var websiteStudio = PickerWebsiteStudio(user);

					// A default-agent template - a broker working in the agent studio - is
					// brokerage-sourced by definition and cannot be switched to AgentListings.
					// Today PickerWebsiteStudio sends a broker to their own website, so this does
					// not fire; it guards the day that line changes.
					if (!user.IsAgent && websiteStudio == WebsiteStudio.AgentWebsite
					                  && !string.Equals(listingSource, ListingSource.BrokerListings, StringComparison.OrdinalIgnoreCase))
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "A default agent's carousel is always built from the brokerage's listings."
						};
					}

					var result = await MediaCarouselBL.SetListingSourceAsync(
						user.IdAppUser, listingSource, websiteStudio);

						return new ProcessActionResult
					{
						Status = result,
						Message = result
							? string.Empty
							: "Listing source update was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * action: "getBrokerListingSlides"
				 *
				 * Every listing belonging to the BROKERAGE, as listing slides, for the
				 * Broker Listings picker. Listing slides only - no custom, location or
				 * neighborhood slides, whatever the carousel happens to contain.
				 *
				 * Slides already on the carousel come back active, so the picker can show
				 * what is already running. Nothing is saved by this call.
				 *
				 * "response": {
				 *		"slides": [ { "idSlide": 0, "idListing": "...", "active": "N", ... } ]
				 * }
				 */
				case GetBrokerListingSlides:
				{
					var slides =
						await MediaCarouselBL.GetBrokerListingSlidesAsync(user.IdAppUser, PickerWebsiteStudio(user));
					var displayOption = PickerWebsiteStudio(user) == WebsiteStudio.BrokerWebsite
						? await MediaCarouselBL.GetBrokerWebsiteDisplayOptionAsync(user)
						: await MediaCarouselBL.GetAgentWebsiteDisplayOptionAsync(user);
					var carousel = new MediaCarousel(slides, displayOption);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { carousel }
					};
				}

				/*
				 * action: "activateBrokerListingSlide"
				 * params - one slide:
				 *		{ "idListing": "5265-l-1-crm151679775..." }   // preferred
				 *		{ "id": 151679775 }                           // accepted; picker ids may be synthetic
				 * params - every listing in the picker:
				 *		{ "id": null }
				 *
				 * Picker slides do not exist in the database until they are activated, so this
				 * CREATES the slide(s): active, origin BrokerSelected, positioned by the insertion
				 * strategy. Bulk creates only what is not on the carousel yet, and skips listings
				 * without an image. Re-fetch getBrokerListingSlides afterwards - slides then carry
				 * their real idSlide, which is what reorderSlides and deactivation need.
				 *
				 * Fails when the carousel source is not "BrokerListings": call setListingSource
				 * first. Agent and brokerage listings are never mixed.
				 */
				case ActivateBrokerListingSlide:
				{
					var idSlide = ActionParameters.GetIntOrNull("Id");
					var idListing = ActionParameters.GetString("IdListing");

					var result = await MediaCarouselBL.ActivateBrokerListingSlideAsync(user.IdAppUser, idSlide,
						idListing, PickerWebsiteStudio(user));

					return new ProcessActionResult
					{
						Status = result,
						Message = result
							? string.Empty
							: "Broker listing slide activation was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * action: "deactivateBrokerListingSlide"
				 * params - one slide:  { "id": 20197 }   // the REAL idSlide, from the picker after activation
				 * params - all:        { "id": null }
				 *
				 * Removes the slide(s) from the carousel. Listing slides have no inactive state, so
				 * this deletes the row(s); the listings stay available in the picker.
				 */
				case DeactivateBrokerListingSlide:
				{
					var idSlide = ActionParameters.GetIntOrNull("Id");

					var result = await MediaCarouselBL.DeactivateBrokerListingSlideAsync(user.IdAppUser, idSlide,
						PickerWebsiteStudio(user));

					return new ProcessActionResult
					{
						Status = result,
						Message = result
							? string.Empty
							: "Broker listing slide removal was unsuccessful! Please try again or contact support."
					};
				}

					
				case GetAgentWebsiteDisplayOption:
				{
					var result = await MediaCarouselBL.GetAgentWebsiteDisplayOptionAsync(user);
					return new ProcessActionResult
					{
						Status = result != null,
						Data = result,
						Message = result != null
							? string.Empty
							: "Slides' display option retrieval was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 3.5
				 * action: "setAgentWebsiteDisplayOption"
				 * params: {
				 *		"activeMedia": string    // "all" || "neighborhood" || "listing" || "custom"
				 *		"listing": string        // "all" || "active" || "inactive"
				 *		"neighborhood": string   // "all" || "active" || "inactive"
				 *		"custom": string         // "all" || "active" || "inactive"
				 * }
				 */
				case SetAgentWebsiteDisplayOption:
				{
					var activeMedia = ActionParameters.GetString("ActiveMedia");
					var listing = ActionParameters.GetString("Listing");
					var neighborhood = ActionParameters.GetString("Neighborhood");
					var custom = ActionParameters.GetString("Custom");

					var autoActivate = ActionParameters.GetBoolOrNull("AutoActivate") ?? true;
					var autoUpdateListings = ActionParameters.GetBoolOrNull("AutoUpdateListings") ?? true;
					var useMediaInRandomOrder = ActionParameters.GetBoolOrNull("UseMediaInRandomOrder") ?? false;

					var displayOption = new DisplayOption
					{
						ActiveMedia = activeMedia,
						Listing = listing,
						Neighborhood = neighborhood,
						Custom = custom,
						AutoActivate = autoActivate,
						AutoUpdateListings = autoUpdateListings,
						UseMediaInRandomOrder = useMediaInRandomOrder
					};

					var response = await MediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(user, displayOption);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides' display option was unsuccessful! Please try again or contact support."
					};
				}
					

				case GetAgentWebsiteSlideSettings:
				{
					var idListing = ActionParameters.GetString("IdListing");

					var response = await MediaCarouselBL.GetAgentWebsiteListingSlideSettingsAsync(user, idListing);
					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = response.Any()
							? string.Empty
							: "Listing slide setting couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				case SetAgentWebsiteSlideSettings:
				{
					var slide = new Slide
					{
						IdSlide = ActionParameters.GetInt("IdSlide"),
						IdListing = ActionParameters.GetString("IdListing"),
						Title = ActionParameters.GetString("Title"),
						Active = ActionParameters.GetString("Active"),
						ClickThroughLink = ActionParameters.GetString("ClickThroughLink"),
						ImageUrl = ActionParameters.GetString("ImageUrl"),
						VideoUrl = ActionParameters.GetString("VideoUrl"),
						Type = ActionParameters.GetString("Type"),
						OrderNo = ActionParameters.GetInt("OrderNo"),
						Location = ActionParameters.GetString("Location")
					};

					var idSlide = await MediaCarouselBL.SetAgentWebsiteSlideSettingsAsync(user, slide);
					return new ProcessActionResult
					{
						Status = idSlide > 0,
						Data = new { idSlide },
						Message = idSlide > 0
							? string.Empty
							: "Slide setting couldn't be set correctly. Please try again or contact support."
					};
				}

				case GetAgentWebsiteVideoLocations:
				{
					var locations = (await MediaCarouselBL.GetAgentWebsiteVideoLocationsAsync(user)).ToList();
					return new ProcessActionResult
					{
						Status = locations.Any(),
						Data = locations,
						Message = locations.Any()
							? string.Empty
							: "Location couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				case GetAgentWebsiteVideosByLocation:
				{
					var idRegion = ActionParameters.GetIntOrNull("IdRegion") ?? 1;
					var slides = (await MediaCarouselBL.GetAgentWebsiteVideosByLocationAsync(user, idRegion)).ToList();
					return new ProcessActionResult
					{
						Status = slides.Any(),
						Data = slides,
						Message = slides.Any()
							? string.Empty
							: "Video slides couldn't be retrieved correctly. Please try again or contact support."
					};
				}


				#region NOT USED ON FE - 21st SEPTEMBER 2026

				/*
				 * Obsolete
				 */
				case SetAgentWebsiteImageSettings:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var title = ActionParameters.GetString("Title");
					var clickThroughLink = ActionParameters.GetString("ClickThroughLink");
					var imageUrl = ActionParameters.GetString("ImageUrl");
					var orderNo = ActionParameters.GetInt("OrderNo");

					var response = await MediaCarouselBL.SetAgentWebsiteImageSlideSettingsAsync(user, id, title,
						clickThroughLink, imageUrl, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * Obsolete
				 */
				case SetAgentWebsiteVideoSettings:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var title = ActionParameters.GetString("Title");
					var clickThroughLink = ActionParameters.GetString("ClickThroughLink");
					var imageUrl = ActionParameters.GetString("ImageUrl");
					var videoUrl = ActionParameters.GetString("VideoUrl");
					var orderNo = ActionParameters.GetInt("OrderNo");

					var response = await MediaCarouselBL.SetAgentWebsiteVideoSlideSettingsAsync(user, id, title,
						clickThroughLink, imageUrl, videoUrl, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide video setting couldn't be set correctly. Please try again or contact support."
					};
				}



				case GetAgentWebsiteAutoActivateNewListingSlides:
				{
					var result = await MediaCarouselBL.GetAgentWebsiteAutoActivateNewListingSlidesAsync(user);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							AutoActivate = result
						}
					};
				}

				case SetAgentWebsiteAutoActivateNewListingSlides:
				{
					var autoActivate = ActionParameters.GetBoolOrNull("AutoActivate") ?? false;

					var response = await MediaCarouselBL.SetAgentWebsiteAutoActivateNewListingSlidesAsync(
						user, autoActivate);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The auto-activation setting for new listing slides was not changed! Please try again or contact support."
					};
				}

				case EnableAgentWebsiteAutoActivateNewListingSlides:
				{
					var response = await MediaCarouselBL.SetAgentWebsiteAutoActivateNewListingSlidesAsync(user, true);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Auto-activation for new listing slides was not enabled! Please try again or contact support."
					};
				}

				case DisableAgentWebsiteAutoActivateNewListingSlides:
				{
					var response = await MediaCarouselBL.SetAgentWebsiteAutoActivateNewListingSlidesAsync(user, false);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Auto-activation for new listing slides was not disabled! Please try again or contact support."
					};
				}



				/*
				 * action: "checkAgentWebsiteNewFeedListings"
				 * params: none
				 *
				 * Listings that appeared in the feed since the last check are put on the carousel as
				 * active slides, when the carousel's auto-activate setting is on. Same job as the
				 * nightly sync, on the same snapshot. Status is whether the check completed - it is
				 * true when there was nothing new.
				 */
				case CheckAgentWebsiteNewFeedListings:
				{
					var response = await MediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(user);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Checking for new listings from the feed was not completed. Please try again or contact support."
					};
				}

				case GetAgentWebsiteHasNewListingsBeenAdded:
				{
					var result = await MediaCarouselBL.GetAgentWebsiteHasNewListingsBeenAddedAsync(user);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							HasNewListingsBeenAdded = result
						}
					};
				}

				case SetAgentWebsiteHasNewListingsBeenAdded:
				{
					var hasNew = ActionParameters.GetBoolOrNull("HasNewListingsBeenAdded") ?? false;

					var response = await MediaCarouselBL.SetAgentWebsiteHasNewListingsBeenAddedAsync(user, hasNew);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The flag HasNewListingsBeenAdded was not saved! Please try again or contact support."
					};
				}

				#endregion NOT USED ON FE - 21st SEPTEMBER 2026


				case GetBrokerWebsiteSlides:
				{
					var type = ActionParameters.GetStringOrNull("Type");

					var slides = await MediaCarouselBL.GetBrokerWebsiteSlidesAsync(user, type);
					var displayOption = await MediaCarouselBL.GetBrokerWebsiteDisplayOptionAsync(user);
					var carousel = new MediaCarousel(slides, displayOption);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							carousel
						}
					};
				}

				case ActivateBrokerWebsiteSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.ActivateBrokerWebsiteSlidesAsync(
						user, id, null, listings, neighborhoods, custom, true);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's slides activation was unsuccessful! Please try again or contact support."
					};
				}

				case DeactivateBrokerWebsiteSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var all = ActionParameters.GetBoolOrNull("All");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.ActivateBrokerWebsiteSlidesAsync(
						user, id, all, listings, neighborhoods, custom, false);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's slides deactivation was unsuccessful! Please try again or contact support."
					};
				}

				case DeleteBrokerWebsiteSlide:
				{
					var id = ActionParameters.GetInt("Id");

					var response = await MediaCarouselBL.DeleteBrokerWebsiteSlideAsync(user, id);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide couldn't be deleted. Please try again or contact support."
					};
				}

				case ReorderBrokerWebsiteSlides:
				{
					var id = ActionParameters.GetInt("Id");
					var index = ActionParameters.GetInt("Index");

					var response = await MediaCarouselBL.ReorderBrokerWebsiteSlidesAsync(user, id, index);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides reordering was unsuccessful! Please try again or contact support."
					};
				}
					

				case GetBrokerWebsiteDisplayOption:
				{
					var result = await MediaCarouselBL.GetBrokerWebsiteDisplayOptionAsync(user);
					return new ProcessActionResult
					{
						Status = result != null,
						Data = result,
						Message = result != null
							? string.Empty
							: "Slides' display option retrieval was unsuccessful! Please try again or contact support."
					};
				}

				case SetBrokerWebsiteDisplayOption:
				{
					var displayOption = new DisplayOption
					{
						ActiveMedia = ActionParameters.GetString("ActiveMedia"),
						Listing = ActionParameters.GetString("Listing"),
						Neighborhood = ActionParameters.GetString("Neighborhood"),
						Custom = ActionParameters.GetString("Custom"),
						AutoActivate = ActionParameters.GetBoolOrNull("AutoActivate") ?? true,
						AutoUpdateListings = ActionParameters.GetBoolOrNull("AutoUpdateListings") ?? true,
						UseMediaInRandomOrder = ActionParameters.GetBoolOrNull("UseMediaInRandomOrder") ?? false
					};

					var response = await MediaCarouselBL.SetBrokerWebsiteDisplayOptionAsync(user, displayOption);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides' display option was unsuccessful! Please try again or contact support."
					};
				}
					

				case GetBrokerWebsiteSlideSettings:
				{
					var idListing = ActionParameters.GetString("IdListing");

					var response = await MediaCarouselBL.GetBrokerWebsiteListingSlideSettingsAsync(user, idListing);
					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = response.Any()
							? string.Empty
							: "Listing slide setting couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				case SetBrokerWebsiteSlideSettings:
				{
					var slide = new Slide
					{
						IdSlide = ActionParameters.GetInt("IdSlide"),
						IdListing = ActionParameters.GetString("IdListing"),
						Title = ActionParameters.GetString("Title"),
						Active = ActionParameters.GetString("Active"),
						ClickThroughLink = ActionParameters.GetString("ClickThroughLink"),
						ImageUrl = ActionParameters.GetString("ImageUrl"),
						VideoUrl = ActionParameters.GetString("VideoUrl"),
						Type = ActionParameters.GetString("Type"),
						OrderNo = ActionParameters.GetInt("OrderNo"),
						Location = ActionParameters.GetString("Location")
					};

					var idSlide = await MediaCarouselBL.SetBrokerWebsiteSlideSettingsAsync(user, slide);
					return new ProcessActionResult
					{
						Status = idSlide > 0,
						Data = new { idSlide },
						Message = idSlide > 0
							? string.Empty
							: "Slide setting couldn't be set correctly. Please try again or contact support."
					};
				}

				case GetBrokerWebsiteVideoLocations:
				{
					var locations = (await MediaCarouselBL.GetBrokerWebsiteVideoLocationsAsync(user)).ToList();
					return new ProcessActionResult
					{
						Status = locations.Any(),
						Data = locations,
						Message = locations.Any()
							? string.Empty
							: "Location couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				case GetBrokerWebsiteVideosByLocation:
				{
					var idRegion = ActionParameters.GetIntOrNull("IdRegion") ?? 1;
					var slides = (await MediaCarouselBL.GetBrokerWebsiteVideosByLocationAsync(user, idRegion)).ToList();
					return new ProcessActionResult
					{
						Status = slides.Any(),
						Data = slides,
						Message = slides.Any()
							? string.Empty
							: "Video slides couldn't be retrieved correctly. Please try again or contact support."
					};
				}


				#region NOT USED ON FE - 21st SEPTEMBER 2026

				case SetBrokerWebsiteImageSettings:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var title = ActionParameters.GetString("Title");
					var clickThroughLink = ActionParameters.GetString("ClickThroughLink");
					var imageUrl = ActionParameters.GetString("ImageUrl");
					var orderNo = ActionParameters.GetInt("OrderNo");

					var response = await MediaCarouselBL.SetBrokerWebsiteImageSlideSettingsAsync(user, id, title,
						clickThroughLink, imageUrl, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
					};
				}

				case SetBrokerWebsiteVideoSettings:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var title = ActionParameters.GetString("Title");
					var clickThroughLink = ActionParameters.GetString("ClickThroughLink");
					var imageUrl = ActionParameters.GetString("ImageUrl");
					var videoUrl = ActionParameters.GetString("VideoUrl");
					var orderNo = ActionParameters.GetInt("OrderNo");

					var response = await MediaCarouselBL.SetBrokerWebsiteVideoSlideSettingsAsync(user, id, title,
						clickThroughLink, imageUrl, videoUrl, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide video setting couldn't be set correctly. Please try again or contact support."
					};
				}



				case GetBrokerWebsiteAutoActivateNewListingSlides:
				{
					var result = await MediaCarouselBL.GetBrokerWebsiteAutoActivateNewListingSlidesAsync(user);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							AutoActivate = result
						}
					};
				}

				case SetBrokerWebsiteAutoActivateNewListingSlides:
				{
					var autoActivate = ActionParameters.GetBoolOrNull("AutoActivate") ?? false;

					var response = await MediaCarouselBL.SetBrokerWebsiteAutoActivateNewListingSlidesAsync(
						user, autoActivate);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The auto-activation setting for new listing slides was not changed! Please try again or contact support."
					};
				}

				case EnableBrokerWebsiteAutoActivateNewListingSlides:
				{
					var response = await MediaCarouselBL.SetBrokerWebsiteAutoActivateNewListingSlidesAsync(user, true);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Auto-activation for new listing slides was not enabled! Please try again or contact support."
					};
				}

				case DisableBrokerWebsiteAutoActivateNewListingSlides:
				{
					var response = await MediaCarouselBL.SetBrokerWebsiteAutoActivateNewListingSlidesAsync(user, false);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Auto-activation for new listing slides was not disabled! Please try again or contact support."
					};
				}



				/*
				 * action: "checkBrokerWebsiteNewFeedListings"
				 * params: none
				 *
				 * Listings that appeared in the feed since the last check are put on the carousel as
				 * active slides, when the carousel's auto-activate setting is on. Same job as the
				 * nightly sync, on the same snapshot. Status is whether the check completed - it is
				 * true when there was nothing new.
				 */
				case CheckBrokerWebsiteNewFeedListings:
				{
					var response = await MediaCarouselBL.CheckBrokerWebsiteNewFeedListingsAsync(user);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Checking for new listings from the feed was not completed. Please try again or contact support."
					};
				}

				case GetBrokerWebsiteHasNewListingsBeenAdded:
				{
					var result = await MediaCarouselBL.GetBrokerWebsiteHasNewListingsBeenAddedAsync(user);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							HasNewListingsBeenAdded = result
						}
					};
				}

				case SetBrokerWebsiteHasNewListingsBeenAdded:
				{
					var hasNew = ActionParameters.GetBoolOrNull("HasNewListingsBeenAdded") ?? false;

					var response = await MediaCarouselBL.SetBrokerWebsiteHasNewListingsBeenAddedAsync(user, hasNew);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The flag HasNewListingsBeenAdded was not saved! Please try again or contact support."
					};
				}

				#endregion NOT USED ON FE - 21st SEPTEMBER 2026


				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}


		/// <summary>
		/// The answer to a broker-studio action from an agent user.
		/// </summary>
		/// <param name="action"></param>
		/// <param name="user"></param>
		private static ProcessActionResult BrokerUserRequired(string action, ApplicationUser user)
			=> new ProcessActionResult
			{
				Status = false,
				Data = new
				{
					Action = action,
					user?.IdAppUser,
					user?.BrokerName,
					user?.IsAgent,
					user?.RecordType
				},
				Message = $"This action \"{action}\" is available to brokerage administrators. Your account \"{user?.IdAppUser} - {user?.IsAgent}\" manages an agent website."
			};

		/// <summary>
		/// The answer to a broker-studio action from an agent user.
		/// </summary>
		private static ProcessActionResult BrokerUserRequired()
			=> new ProcessActionResult
			{
				Status = false,
				Message = "This option is available to brokerage administrators. Your account manages an agent website."
			};

		/// <summary>
		/// The Broker Listings picker is the one place the studio still follows the USER TYPE: an
		/// agent's picker is in the agent studio, a broker's in the broker studio. That is today's
		/// behaviour, kept as it is on purpose - the picker actions were not part of the studio
		/// split. If the picker ever needs to reach the default agent for a broker, this is the
		/// single line to change.
		/// </summary>
		private static WebsiteStudio PickerWebsiteStudio(ApplicationUser user)
			=> user.IsAgent ? WebsiteStudio.AgentWebsite : WebsiteStudio.BrokerWebsite;

	}
}
