using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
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

		private const string GetBrokerListingSlides = "getBrokerListingSlides";
		private const string GetListingSource = "getListingSource";
		private const string SetListingSource = "setListingSource";
		private const string ActivateBrokerListingSlide = "activateBrokerListingSlide";
		private const string DeactivateBrokerListingSlide = "deactivateBrokerListingSlide";

		private const string GetBrokerSlides = "getBrokerSlides";
		private const string ActivateBrokerSlides = "activateBrokerSlides";
		private const string DeactivateBrokerSlides = "deactivateBrokerSlides";

		private const string GetAutoActivateNewListingSlides = "getAutoActivateNewListingSlides";
		private const string AutoActivateNewListingSlides = "autoActivateNewListingSlides";
		private const string EnableAutoActivateNewListingSlides = "enableAutoActivateNewListingSlides";
		private const string DisableAutoActivateNewListingSlides = "disableAutoActivateNewListingSlides";

		private const string GetHasNewListingsBeenAdded = "getHasNewListingsBeenAdded";
		private const string SetHasNewListingsBeenAdded = "setHasNewListingsBeenAdded";
		private const string CheckNewFeedListings = "checkNewFeedListings";

		private const string GetSlides = "getSlides";
		private const string ActivateSlides = "activateSlides";
		private const string DeactivateSlides = "deactivateSlides";

		private const string DeleteSlide = "deleteSlide";
		private const string SetDisplaySlides = "setDisplaySlides";
		private const string GetDisplaySlides = "getDisplaySlides";
		private const string ReorderSlides = "reorderSlides";

		private const string GetSlideSettings = "getSlideSettings";
		private const string SetSlideSettings = "setSlideSettings";
		private const string SetImageSettings = "setImageSettings";
		private const string SetVideoSettings = "setVideoSettings";

		private const string GetVideoLocations = "getVideoLocations";
		private const string GetVideosByLocation = "getVideosByLocation";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IMediaCarouselBL MediaCarouselBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/*
				 * 3.1
				 * action: "getSlides" //should return Listings and Custom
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
				case GetSlides:
				{
					var type = ActionParameters.GetStringOrNull("Type");

					var slides = await MediaCarouselBL.GetAgentSlidesAsync(user, type,
						LeadManagementHelper.AdminAPIUrl);
					var displayOption = await MediaCarouselBL.GetDisplayOptionAsync(user.IdAppUser, !user.IsBroker);
					var carousel = new MediaCarousel(slides, displayOption);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { carousel }
					};
				}

				case GetBrokerSlides:
				{
					var type = ActionParameters.GetStringOrNull("Type");

					var slides = await MediaCarouselBL.GetBrokerSlidesAsync(user.IdAppUser, type);
					var displayOption = await MediaCarouselBL.GetDisplayOptionAsync(user.IdAppUser, !user.IsBroker);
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
					var slides = await MediaCarouselBL.GetBrokerListingSlidesAsync(user.IdAppUser, !user.IsBroker);
					var displayOption = await MediaCarouselBL.GetDisplayOptionAsync(user.IdAppUser, !user.IsBroker);
					var carousel = new MediaCarousel(slides, displayOption);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { carousel }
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
					var listingSource = await MediaCarouselBL.GetListingSourceAsync(user.IdAppUser, !user.IsBroker);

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

					var result = await MediaCarouselBL.SetListingSourceAsync(
						user.IdAppUser, listingSource, !user.IsBroker);

					return new ProcessActionResult
					{
						Status = result,
						Message = result
							? string.Empty
							: "Listing source update was unsuccessful! Please try again or contact support."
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
						idListing, !user.IsBroker);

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
						!user.IsBroker);

					return new ProcessActionResult
					{
						Status = result,
						Message = result
							? string.Empty
							: "Broker listing slide removal was unsuccessful! Please try again or contact support."
					};
				}

				case ActivateBrokerSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.BrokerSlidesActivationAsync(
						user.IdAppUser, id, null, listings, neighborhoods, custom, true);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's slides activation was unsuccessful! Please try again or contact support."
					};
				}

				case DeactivateBrokerSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var all = ActionParameters.GetBoolOrNull("All");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.BrokerSlidesActivationAsync(
						user.IdAppUser, id, all, listings, neighborhoods, custom, false);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's slides deactivation was unsuccessful! Please try again or contact support."
					};
				}

				case GetAutoActivateNewListingSlides:
				{
					var result = await MediaCarouselBL.GetAutoActivateNewListingSlidesAsync(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							AutoActivate = result
						}
					};
				}

				case AutoActivateNewListingSlides:
				{
					var autoActivate = ActionParameters.GetBoolOrNull("AutoActivate") ?? false;

					var response = await MediaCarouselBL.AutoActivateNewListingSlidesAsync(
						user.IdAppUser, autoActivate);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's auto-activation for the new listing slides was not changed! Please try again or contact support."
					};
				}

				case EnableAutoActivateNewListingSlides:
				{
					var response = await MediaCarouselBL.AutoActivateNewListingSlidesAsync(user.IdAppUser, true);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's auto-activation for the new listing slides was not enabled! Please try again or contact support."
					};
				}

				case DisableAutoActivateNewListingSlides:
				{
					var response = await MediaCarouselBL.AutoActivateNewListingSlidesAsync(user.IdAppUser, false);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's auto-activation for the new listing slides was not disabled! Please try again or contact support."
					};
				}

				case GetHasNewListingsBeenAdded:
				{
					var result = await MediaCarouselBL.GetHasNewListingsBeenAddedAsync(user.IdAppUser);
					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							HasNewListingsBeenAdded = result
						}
					};
				}

				case SetHasNewListingsBeenAdded:
				{
					var hasNew = ActionParameters.GetBoolOrNull("HasNewListingsBeenAdded") ?? false;

					var response = await MediaCarouselBL.SetHasNewListingsBeenAddedAsync(user.IdAppUser, hasNew);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Broker's flag HasNewListingsBeenAdded was not save successfully! Please try again or contact support."
					};
				}

				case CheckNewFeedListings:
				{
					// TODO: This should be replace with the call for MediaCarouselBL.CheckNewFeedListingsThrottled, if approved.
					var response = await MediaCarouselBL.CheckNewFeedListings(user.IdAppUser);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Checking for new listings from ES feed was not successfully completed. Please try again or contact support."
					};
				}

				/*
				 * 3.2
				 * action: "deactivateSlides"
				 * params: {
				 * 		"id": 434, // number or null
				 *		"all": false,
				 *		"listings": false,
				 *		"neighborhoods": false,
				 *		"custom": false
				 * }
				 */
				case DeactivateSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var all = ActionParameters.GetBoolOrNull("All");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.SlidesActivationAsync(user.IdAppUser, id, all, listings,
						neighborhoods, custom, false, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides deactivation was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 3.3
				 * action: "activateSlides"
				 * params: {
				 *		"id": null,
				 *		"listings": true,
				 *		"neighborhoods": false,
				 *		"custom": false
				 * }
				 */
				case ActivateSlides:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var listings = ActionParameters.GetBool("Listings");
					var neighborhoods = ActionParameters.GetBool("Neighborhoods");
					var custom = ActionParameters.GetBool("Custom");

					var response = await MediaCarouselBL.SlidesActivationAsync(user.IdAppUser, id, null, listings,
						neighborhoods, custom, true, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides activation was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 3.4
				 * action: "reorderSlides"
				 * params: {
				 *		"id": 433,
				 *		"index": 4 // new position
				 * }
				 */
				case ReorderSlides:
				{
					var id = ActionParameters.GetInt("Id");
					var index = ActionParameters.GetInt("Index");

					var response = await MediaCarouselBL.ReorderSlidesAsync(user, id, index, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides reordering was unsuccessful! Please try again or contact support."
					};
				}

				/*
				 * 3.5
				 * action: "displaySlides"
				 * params: {
				 *		"activeMedia": string    // "all" || "neighborhood" || "listing" || "custom"
				 *		"listing": string        // "all" || "active" || "inactive"
				 *		"neighborhood": string   // "all" || "active" || "inactive"
				 *		"custom": string         // "all" || "active" || "inactive"
				 * }
				 */
				case SetDisplaySlides:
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

					var response = await MediaCarouselBL.SetDisplayOptionAsync(
						user.IdAppUser, displayOption, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slides' display option was unsuccessful! Please try again or contact support."
					};
				}

				case GetDisplaySlides:
				{
					var result = await MediaCarouselBL.GetDisplayOptionAsync(user.IdAppUser, !user.IsBroker);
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
				 * 3.6
				 * action: "deleteSlide"
				 * params: {
				 *		"id": 3442
				 * }
				 */
				case DeleteSlide:
				{
					var id = ActionParameters.GetInt("Id");

					var response = await MediaCarouselBL.DeleteSlideAsync(user.IdAppUser, id, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide couldn't be deleted. Please try again or contact support."
					};
				}

				case GetSlideSettings:
				{
					var idListing = ActionParameters.GetString("IdListing");

					var response = await MediaCarouselBL.GetListingSlideSettingsAsync(
						user.IdAppUser, idListing, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = response.Any()
							? string.Empty
							: "Listing slide setting couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				case SetSlideSettings:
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

					var idSlide = await MediaCarouselBL.SetSlideSettingsAsync(user.IdAppUser, slide, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = idSlide > 0,
						Data = new { idSlide },
						Message = idSlide > 0
							? string.Empty
							: "Slide setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * Obsolete
				 */
				case SetVideoSettings:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var title = ActionParameters.GetString("Title");
					var clickThroughLink = ActionParameters.GetString("ClickThroughLink");
					var imageUrl = ActionParameters.GetString("ImageUrl");
					var videoUrl = ActionParameters.GetString("VideoUrl");
					var orderNo = ActionParameters.GetInt("OrderNo");

					var response = await MediaCarouselBL.SetVideoSlideSettingsAsync(user.IdAppUser, id, title,
						clickThroughLink, imageUrl, videoUrl, orderNo, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide video setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * Obsolete
				 */
				case SetImageSettings:
				{
					var id = ActionParameters.GetIntOrNull("Id");
					var title = ActionParameters.GetString("Title");
					var clickThroughLink = ActionParameters.GetString("ClickThroughLink");
					var imageUrl = ActionParameters.GetString("ImageUrl");
					var orderNo = ActionParameters.GetInt("OrderNo");

					var response = await MediaCarouselBL.SetImageSlideSettingsAsync(user.IdAppUser, id, title,
						clickThroughLink, imageUrl, orderNo, !user.IsBroker);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
					};
				}

				case GetVideoLocations:
				{
					var locations = (await MediaCarouselBL.GetVideoLocationsAsync(
						user.IdAppUser, !user.IsBroker)).ToList();
					return new ProcessActionResult
					{
						Status = locations.Any(),
						Data = locations,
						Message = locations.Any()
							? string.Empty
							: "Location couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				case GetVideosByLocation:
				{
					var idRegion = ActionParameters.GetIntOrNull("IdRegion") ?? 1;
					var slides = (await MediaCarouselBL.GetVideosByLocationAsync(
						user.IdAppUser, idRegion, !user.IsBroker)).ToList();
					return new ProcessActionResult
					{
						Status = slides.Any(),
						Data = slides,
						Message = slides.Any()
							? string.Empty
							: "Video slides couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
