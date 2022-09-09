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
					var type = ActionParameters.Exists("type") ? ActionParameters.GetString("type") : null;

					var slides = (await MediaCarouselBL.GetSlidesAsync(user.IdAppUser, type)).ToList();
					var displayOption = await MediaCarouselBL.GetDisplayOptionAsync(user.IdAppUser);
					var carousel = new MediaCarousel(slides, displayOption);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { carousel }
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
					var id = ActionParameters.GetIntOrNull("id");
					var all = ActionParameters.GetBoolOrNull("all");
					var listings = ActionParameters.GetBool("listings");
					var neighborhoods = ActionParameters.GetBool("neighborhoods");
					var custom = ActionParameters.GetBool("custom");

					var response = await MediaCarouselBL.SlidesActivationAsync(user.IdAppUser, id, all, listings,
						neighborhoods, custom, false);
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
					var id = ActionParameters.GetIntOrNull("id");
					var listings = ActionParameters.GetBool("listings");
					var neighborhoods = ActionParameters.GetBool("neighborhoods");
					var custom = ActionParameters.GetBool("custom");

					var response = await MediaCarouselBL.SlidesActivationAsync(user.IdAppUser, id, null, listings,
						neighborhoods, custom, true);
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
					var id = ActionParameters.GetInt("id");
					var index = ActionParameters.GetInt("index");

					var response = await MediaCarouselBL.ReorderSlidesAsync(user.IdAppUser, id, index);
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
					var activeMedia = ActionParameters.GetString("activeMedia");
					var listing = ActionParameters.GetString("listing");
					var neighborhood = ActionParameters.GetString("neighborhood");
					var custom = ActionParameters.GetString("custom");

					var autoActivate = ActionParameters.GetBoolOrNull("AutoActivate") ?? true;
					var autoUpdateListings = ActionParameters.GetBoolOrNull("AutoUpdateListings") ?? true;
					var useMediaInRandomOrder = ActionParameters.GetBoolOrNull("useMediaInRandomOrder") ?? false;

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

					var response = await MediaCarouselBL.SetDisplayOptionAsync(user.IdAppUser, displayOption);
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
					var result = await MediaCarouselBL.GetDisplayOptionAsync(user.IdAppUser);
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
					var id = ActionParameters.GetInt("id");

					var response = await MediaCarouselBL.DeleteSlideAsync(user.IdAppUser, id);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide couldn't be deleted. Please try again or contact support."
					};
				}

				/*
				 * 3.7
				 * action: "getSlideSettings"
				 * params: {
				 *		"idListing": "680-l-2772330-lh-3yd-mreisme-1522321"
				 * }
				 *
				 * response:{
				 *		"photos": [{
				 *			"orderNo": 1,
				 *			"value": "http://lh.rdcpix.com/36c58d2a18ea8bcd76f1ee9f2351f9bbl-f2333918056r.jpg",
				 *			"active": true
				 *		}, {
				 *			"orderNo": 2,
				 *			"value": "http://lh.rdcpix.com/36c58d2a18ea8bcd76f1ee9f2351f9bbl-f2333918056r.jpg",
				 *			"isVideo": true
				 *		}...],
				 *		"title": "113 Tideland Drive,,Elizabeth City:3/$ 319,900"
				 * }
				 */
				case GetSlideSettings:
				{
					var idListing = ActionParameters.GetString("idListing");

					var response = await MediaCarouselBL.GetListingSlideSettingsAsync(user.IdAppUser, idListing);
					return new ProcessActionResult
					{
						Status = true,
						Data = response,
						Message = response.Any()
							? string.Empty
							: "Listing slide setting couldn't be retrieved correctly. Please try again or contact support."
					};
				}

				/*
				 * 3.8
				 * action: "setSlideSettings"
				 * params: {
				 *		"idListing": "680-l-2772330-lh-3yd-mreisme-1522321",
				 *		"title": "New listing",
				 *		"orderNo": 1
				 * }
				 */
				case SetSlideSettings:
				{
					var idListing = ActionParameters.GetString("idListing");
					var title = ActionParameters.GetString("title");
					var orderNo = ActionParameters.GetInt("orderNo");

					var response = await MediaCarouselBL.SetListingSlideSettingsAsync(user.IdAppUser, idListing, title, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * 3.9
				 * action: "setVideoSettings"
				 * params: {
				 *		"id": 4324, // null if new video will be added,
				 *		"title": "New video",
				 *		"clickThroughLink": "",
				 *		"imageUrl": "url",
				 *		"videoUrl": "url"
				 * }
				 */
				case SetVideoSettings:
				{
					var id = ActionParameters.GetIntOrNull("id");
					var title = ActionParameters.GetString("title");
					var clickThroughLink = ActionParameters.GetString("clickThroughLink");
					var imageUrl = ActionParameters.GetString("imageUrl");
					var videoUrl = ActionParameters.GetString("videoUrl");
					var orderNo = ActionParameters.GetInt("orderNo");

					var response = await MediaCarouselBL.SetVideoSlideSettingsAsync(user.IdAppUser, id, title,
						clickThroughLink, imageUrl, videoUrl, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide video setting couldn't be set correctly. Please try again or contact support."
					};
				}

				/*
				 * 3.11
				 * action: "setImageSettings"
				 * params: {
				 *		"id": 4343, // null if new video will be added
				 *		"title": "",
				 *		"clickThroughLink": ""
				 * }
				 */
				case SetImageSettings:
				{
					var id = ActionParameters.GetIntOrNull("id");
					var title = ActionParameters.GetString("title");
					var clickThroughLink = ActionParameters.GetString("clickThroughLink");
					var imageUrl = ActionParameters.GetString("imageUrl");
					var orderNo = ActionParameters.GetInt("orderNo");

					var response = await MediaCarouselBL.SetImageSlideSettingsAsync(user.IdAppUser, id, title, 
						clickThroughLink, imageUrl, orderNo);
					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Slide image setting couldn't be set correctly. Please try again or contact support."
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
