using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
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
		private readonly IAgentWebsiteManagementDAL _agentWebsiteManagementDAL;

		public MediaCarouselBL(IMediaCarouselDAL mediaCarouselDAL, IListingsBL listingsBL, IAdminToolBL adminToolBL, IAgentWebsiteManagementDAL agentWebsiteManagementDAL)
		{
			_mediaCarouselDAL = mediaCarouselDAL;
			_listingsBL = listingsBL;
			_adminToolBL = adminToolBL;
			_agentWebsiteManagementDAL = agentWebsiteManagementDAL;
		}

		public async Task<IEnumerable<Slide>> GetSlidesAsync(ApplicationUser user, string type = null, string adminApiUrl = null)
		{
			var result = await _mediaCarouselDAL.GetSlidesAsync(user.IdAppUser, type, !user.IsBroker);
			var slides = Mapper.Map<IEnumerable<Slide>>(result).ToList();
			if (type != null)
			{
				return Mapper.Map<IEnumerable<Slide>>(result);
			}

			var initSlides = false;
			if (slides.All(i => i.Type != SlideType.listing.ToString()))
			{
				initSlides = await InitListingSlidesAsync(user.IdAppUser, !user.IsBroker);
			}

			if (adminApiUrl != null && slides.All(i => i.Type != SlideType.neighborhood.ToString()))
			{
				var pDate = await _agentWebsiteManagementDAL.GetLastPublishDate(user.IdAppUser);
				if (pDate == null)
				{
					initSlides = initSlides || await InitNeighborhoodSlidesAsync(user, adminApiUrl, !user.IsBroker);
				}
			}

			return initSlides
				? Mapper.Map<IEnumerable<Slide>>(await _mediaCarouselDAL.GetSlidesAsync(user.IdAppUser, type, !user.IsBroker))
				: Mapper.Map<IEnumerable<Slide>>(result);
		}

		public async Task<bool> SlidesActivationAsync(int idAppUser, int? id, bool? all, bool listings, bool neighborhoods, bool custom, bool activate, bool isAgent = true)
			=> id.HasValue
				? await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, activate, id.Value, isAgent) > 0
				: all.HasValue
					? await _mediaCarouselDAL.SlidesActivationAllAsync(idAppUser, activate, isAgent) > 0
					: await _mediaCarouselDAL.SlidesActivationByTabAsync(idAppUser, activate,
						listings, neighborhoods, custom, isAgent) > 0;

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

		public async Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing, bool isAgent = true)
		{
			var result = await _mediaCarouselDAL.GetListingSlideSettingsAsync(idAppUser, idListing, isAgent);
			return Mapper.Map<List<Slide>>(result);
		}

		public async Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide, bool isAgent = true)
		{
			var slideInfo = Mapper.Map<SlideInfo>(slide);
			return (await _mediaCarouselDAL.SetSlideSettingsAsync(idAppUser, slideInfo, isAgent)).ToList().FirstOrDefault();
		}

		public async Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true)
			=> await _mediaCarouselDAL.SetImageSlideSettingsAsync(idAppUser, id, title, clickThroughLink, imageUrl, orderNo, isAgent) > 0;

		public async Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true)
			=> await _mediaCarouselDAL.SetVideoSlideSettingsAsync(idAppUser, id, title, clickThroughLink, imageUrl, videoUrl, orderNo, isAgent) > 0;

		private async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides, bool isAgent = true)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);
			return await _mediaCarouselDAL.SaveSlidesAsync(idAppUser, slidesInfo, isAgent) > 0;
		}

		private async Task<bool> InitListingSlidesAsync(int idAppUser, bool isAgent = true)
		{
			var filters = new Dictionary<string, object>
			{
				{ "maxrecords", 1000 }
			};

			var myListings = await _listingsBL.GetFilteredListingsAsync(filters, ListingFilterType.AgentListings);
			if (!(myListings.Item1?.Count() > 0))
			{
				return false;
			}

			var listingSlides = Mapper.Map<IEnumerable<Slide>>(myListings.Item1).ToList();
			foreach (var slide in listingSlides)
			{
				slide.Type = SlideType.listing.ToString();
				slide.Active = "N";
			}

			return await SaveSlidesAsync(idAppUser, listingSlides, isAgent);
		}

		private async Task<bool> InitNeighborhoodSlidesAsync(ApplicationUser user, string adminApiUrl, bool isAgent = true)
		{
			var affinitySlides = (await _adminToolBL.GetPremiumAgentWebsiteFromAffinityAsync(
				adminApiUrl, user.CurrentContext.IdAccountGroup, user.CurrentContext.IdAgent))?.slides;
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
	}
}
