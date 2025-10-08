using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Common;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class MediaCarouselBL : BaseBL, IMediaCarouselBL
	{
		private readonly IMediaCarouselDAL _mediaCarouselDAL;
		private readonly IListingsBL _listingsBL;
		private readonly IAdminToolBL _adminToolBL;
		private readonly IWebsiteManagementDAL _websiteManagementDAL;

		public MediaCarouselBL(IMediaCarouselDAL mediaCarouselDAL, IListingsBL listingsBL,
			IAdminToolBL adminToolBL, IWebsiteManagementDAL websiteManagementDAL)
		{
			_mediaCarouselDAL = mediaCarouselDAL;
			_listingsBL = listingsBL;
			_adminToolBL = adminToolBL;
			_websiteManagementDAL = websiteManagementDAL;
		}

		/// <summary>
		/// Get the slides for Broker's Media Carousel
		/// </summary>
		/// <param name="user">the logged-in user</param>
		/// <param name="type">the parameter send from UI</param>
		/// <param name="adminApiUrl">URL used for retrieving neighborhood slides</param>
		/// <returns></returns>
		public async Task<IEnumerable<Slide>> GetBrokerSlidesAsync(ApplicationUser user, string type = null)
		{
			// if the user preselected listing slides only
			if (type == SlideType.listing.ToString())
			{
				return await GetListingSlidesAsync(user);
			}

			// if the user preselected any other type, get them directly from DB (this was the old functionality)
			var dbSlides = await GetDbSlidesWithMappingAsync(user, type);
			if (!string.IsNullOrWhiteSpace(type))
			{
				return dbSlides;
			}

			// if the type is null, from the slides from the DB, remove all listing slides
			var nonListingSlides = dbSlides.Where(s => s.Type != SlideType.listing.ToString()).ToList();

			// get the listing slides from the new functionality, and
			var listingSlides = (await GetListingSlidesAsync(user)).ToList();

			// merge it with the rest of the slides.
			return SlideComparer.CombineSlides(nonListingSlides, listingSlides);
		}

		/// <summary>
		/// Old method for getting the listing slides for Media Carousel - used only on Agent side now
		/// </summary>
		/// <param name="user">the logged-in user</param>
		/// <returns></returns>
		public async Task<IEnumerable<Slide>> GetListingSlidesAsync(ApplicationUser user)
		{
			// get and process the ES feed listings
			var myExclusiveListings = (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();
			if (!myExclusiveListings.Any())
			{
				return new List<Slide>();
			}

			var listingSlides = Mapper.Map<List<Slide>>(myExclusiveListings);

			var feedListingSlides = SlideHelper.ProcessListingSlidesFromFeed(listingSlides).ToList();

			// get and map the active listing slides from the DB
			var dbListingSlideInfos = await GetDbSlidesAsync(user, SlideType.listing.ToString());
			if (!dbListingSlideInfos.Any())
			{
				return feedListingSlides;
			}

			var dbListingSlides = Mapper.Map<IEnumerable<Slide>>(dbListingSlideInfos);
			var dbActiveListingSlides = dbListingSlides
				.Where(s => string.Equals(s.Active?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
				.ToList();


			// get the slides from the DB that are still available in the current ES feed
			var activeSlides = SlideComparer.GetCommonSlides(dbActiveListingSlides, feedListingSlides);

			// get the slides that are in the ES feed but are not in in the DB
			var inactiveSlides = SlideComparer.GetUniqueSlides(feedListingSlides, dbActiveListingSlides);

			return SlideComparer.CombineSlides(activeSlides, inactiveSlides);
		}

		/// <summary>
		/// Get the slides for Broker's Media Carousel
		/// </summary>
		/// <param name="user">the logged-in user</param>
		/// <param name="type">the parameter send from UI</param>
		/// <param name="adminApiUrl">URL used for retrieving neighborhood slides</param>
		/// <returns></returns>
		public async Task<IEnumerable<Slide>> GetSlidesAsync(ApplicationUser user, 
			string type = null, string adminApiUrl = null)
		{
			var dbSlides = (await GetDbSlidesWithMappingAsync(user, type)).ToList();

			// if the user preselected any type, get them directly from DB (this was the old functionality)
			if (type != null)
			{
				return dbSlides;
			}

			return await InitializeListingNeighborhoodSlides(user, adminApiUrl, dbSlides)
				? await GetDbSlidesWithMappingAsync(user, type)
				: dbSlides;
		}

		public async Task<IEnumerable<Location>> GetVideoLocationsAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetVideoLocationsAsync(idAppUser, isAgent);

			return Mapper.Map<List<Location>>(result);
		}

		public async Task<IEnumerable<Slide>> GetVideosByLocationAsync(int idAppUser, int idRegion, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetVideosByLocationAsync(idAppUser, idRegion, isAgent);

			return Mapper.Map<List<Slide>>(result);
		}

		public async Task<bool> SlidesActivationAsync(int idAppUser, int? id, bool? all,
			bool listings, bool neighborhoods, bool custom, bool activate, bool isAgent = true)
			=> id.HasValue
				? await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, activate, id.Value, isAgent) > 0
				: all.HasValue
					? await _mediaCarouselDAL.SlidesActivationAllAsync(idAppUser, activate, isAgent) > 0
					: await _mediaCarouselDAL.SlidesActivationByTabAsync(idAppUser, activate, listings, neighborhoods,
						custom, isAgent) > 0;

		public async Task<bool> ReorderSlidesAsync(ApplicationUser user, int id, int newOrderNo)
		{
			var allSlides = (await GetSlidesAsync(user)).ToList();

			// check for index out of bounds and for no slides
			if (id <= 0 || newOrderNo <= 0 || !allSlides.Any())
			{
				return false;
			}

			// get slide for requested id
			var reorderedSlide = allSlides.FirstOrDefault(slide => slide.IdSlide == id);
			if (reorderedSlide == null)
			{
				return false;
			}

			// if slide already on order no position, return true
			if (reorderedSlide.OrderNo == newOrderNo)
			{
				return true;
			}

			// order slides in an array
			var orderedSlides = allSlides.OrderBy(s => s.OrderNo).ToArray();
			if (newOrderNo > orderedSlides.Length)
			{
				return false;
			}

			// make sure you have consecutive values for order numbers
			for (var slideIndex = 0; slideIndex < orderedSlides.Length; slideIndex++)
			{
				orderedSlides[slideIndex].OrderNo = slideIndex + 1;
			}

			// if slide already on order no position, return true
			if (reorderedSlide.OrderNo == newOrderNo)
			{
				return true;
			}

			// make room for new order
			if (newOrderNo < reorderedSlide.OrderNo)
			{
				for (var i = newOrderNo - 1; i < reorderedSlide.OrderNo - 1; i++)
				{
					orderedSlides[i].OrderNo++;
				}
			}
			else
			{
				for (var i = reorderedSlide.OrderNo; i < newOrderNo; i++)
				{
					orderedSlides[i].OrderNo--;
				}
			}

			// place element on newOrderNo position and save list
			reorderedSlide.OrderNo = newOrderNo;
			return await SaveSlidesAsync(user.IdAppUser, orderedSlides.ToList(), !user.IsBroker);
		}

		public async Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption, bool isAgent = true)
		{
			var displayOptionInfo = Mapper.Map<DisplayOptionInfo>(displayOption);
			return await _mediaCarouselDAL.SetDisplayOptionAsync(idAppUser, displayOptionInfo, isAgent) > 0;
		}

		public async Task<DisplayOption> GetDisplayOptionAsync(int idAppUser, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetDisplayOptionAsync(idAppUser, isAgent);
			var savedDisplayOption = Mapper.Map<DisplayOption>(result);

			var currentDisplayOption = new DisplayOption();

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

			return currentDisplayOption;
		}

		public async Task<bool> DeleteSlideAsync(int idAppUser, int id, bool isAgent = true)
		{
			// TODO: CLM-16486
			// on deleteSlide action you should make sure you delete image when type === "custom".
			// the image was generated on the FE using "/serviceProxy/awsService/uploadpublicmulti" and send the "imageUrl".
			return await _mediaCarouselDAL.DeleteSlideAsync(idAppUser, id, isAgent) > 0;
		}

		public async Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser,
			string idListing, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetListingSlideSettingsAsync(idAppUser, idListing, isAgent);
			return Mapper.Map<List<Slide>>(result);
		}

		public async Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide, bool isAgent = true)
		{
			var slideInfo = Mapper.Map<SlideInfo>(slide);
			return (await _mediaCarouselDAL.SetSlideSettingsAsync(idAppUser, slideInfo, isAgent)).FirstOrDefault();
		}

		public async Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? id, string title,
			string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true)
			=> await _mediaCarouselDAL.SetImageSlideSettingsAsync(idAppUser, id, title,
				clickThroughLink, imageUrl, orderNo, isAgent) > 0;

		public async Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title,
			string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true)
			=> await _mediaCarouselDAL.SetVideoSlideSettingsAsync(idAppUser, id, title,
				clickThroughLink, imageUrl, videoUrl, orderNo, isAgent) > 0;


		private async Task<IEnumerable<SlideInfo>> GetDbSlidesAsync(ApplicationUser user, string type)
			=> await _mediaCarouselDAL.GetSlidesAsync(user.IdAppUser, type, !user.IsBroker);

		private async Task<IEnumerable<Slide>> GetDbSlidesWithMappingAsync(ApplicationUser user, string type)
			=> await GetDbSlidesAsync(user, type) is var slides &&
			   slides.Any()
				? Mapper.Map<IEnumerable<Slide>>(slides)
				: Enumerable.Empty<Slide>();


		private async Task<bool> InitializeListingNeighborhoodSlides(ApplicationUser user, 
			string adminApiUrl, List<Slide> dbSlides)
		{
			var initSlides = false;

			// check DB slides for listings
			if (dbSlides.ContainsNotSlideType(SlideType.listing))
			{
				// if it's true, there are no listing slides in the DB, so it needs to be initialized
				initSlides = await InitListingSlidesAsync(user.IdAppUser, !user.IsBroker);
			}

			// check DB slides for neighborhoods
			if (adminApiUrl != null && !dbSlides.ContainsNotSlideType(SlideType.neighborhood))
			{
				// if it's true, there are no neighborhood slides in the DB, so it needs to be initialized - only if the website wasn't published yet
				var pDate = await _websiteManagementDAL.GetLastPublishDate(user.IdAppUser);
				if (pDate == null)
				{
					initSlides = initSlides || await InitNeighborhoodSlidesAsync(user, adminApiUrl, !user.IsBroker);
				}
			}

			return initSlides;
		}

		private async Task<bool> InitListingSlidesAsync(int idAppUser, bool isAgent = true)
		{
			var myListings = (await _listingsBL.GetExclusiveListingsFeedAsync()).ToList();
			if (!myListings.Any())
			{
				return false;
			}

			var listingSlides = Mapper.Map<IEnumerable<Slide>>(myListings).ToList();

			foreach (var slide in listingSlides)
			{
				slide.Type = SlideType.listing.ToString();
				slide.Active = "Y";
			}

			return await SaveSlidesAsync(idAppUser, listingSlides, isAgent);
		}

		private async Task<bool> InitNeighborhoodSlidesAsync(ApplicationUser user, 
			string adminApiUrl, bool isAgent = true)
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
			}

			return await SaveSlidesAsync(user.IdAppUser, slides, isAgent);
		}

		private async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides, bool isAgent = true)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);

			return await _mediaCarouselDAL.SaveSlidesAsync(idAppUser, slidesInfo, isAgent) > 0;
		}
	}
}
