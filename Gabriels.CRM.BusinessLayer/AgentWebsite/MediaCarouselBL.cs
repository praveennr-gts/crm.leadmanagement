using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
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

		public MediaCarouselBL(IMediaCarouselDAL mediaCarouselDAL, IListingsBL listingsBL)
		{
			_mediaCarouselDAL = mediaCarouselDAL;
			_listingsBL = listingsBL;
		}

		public async Task<IEnumerable<Slide>> GetSlidesAsync(int idAppUser, string type = null)
		{
			var result = await _mediaCarouselDAL.GetSlidesAsync(idAppUser, type);
			var slides = Mapper.Map<IEnumerable<Slide>>(result);
			if (type != null || slides.Where(i => i.Type == "listing").Any())
			{
				return Mapper.Map<IEnumerable<Slide>>(result);
			}

			Dictionary<string, object> filters = new Dictionary<string, object>();
			filters.Add("maxrecords", 1000);
			var myListings = await _listingsBL.GetFilteredListingsAsync(
								filters,
								Entities.Enums.ListingFilterType.AgentListings);
			if (myListings.Item1?.Count() > 0)
			{
				var listingSlides = Mapper.Map<IEnumerable<Slide>>(myListings.Item1);

				foreach (var ls in listingSlides)
				{
					ls.Type = "listing";
					ls.Active = "N";
				}
				var saved = await SaveSlidesAsync(idAppUser, listingSlides);

				if (saved)
				{
					return Mapper.Map<IEnumerable<Slide>>(await _mediaCarouselDAL.GetSlidesAsync(idAppUser, type));
				}
			}

			return Mapper.Map<IEnumerable<Slide>>(result);
		}

		public async Task<bool> SlidesActivationAsync(int idAppUser, int? id,
			bool? all, bool listings, bool neighborhoods, bool custom, bool activate)
		{
			if (id.HasValue)
			{
				return await _mediaCarouselDAL.SlidesActivationByIdAsync(idAppUser, activate, id.Value) > 0;
			}
			else if (all.HasValue)
			{
				return await _mediaCarouselDAL.SlidesActivationAllAsync(idAppUser, activate) > 0;
			}

			return await _mediaCarouselDAL.SlidesActivationByTabAsync(idAppUser, activate,
				listings, neighborhoods, custom) > 0;
		}

		public async Task<bool> ReorderSlidesAsync(int idAppUser, int id, int newOrderNo)
		{
			var allSlides = (await GetSlidesAsync(idAppUser)).ToList();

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
			return await SaveSlidesAsync(idAppUser, orderedSlides.ToList());
		}

		public async Task<bool> SetDisplayOptionAsync(int idAppUser, DisplayOption displayOption)
		{
			var displayOptionInfo = Mapper.Map<DisplayOptionInfo>(displayOption);
			return await _mediaCarouselDAL.SetDisplayOptionAsync(idAppUser, displayOptionInfo) > 0;
		}

		public async Task<DisplayOption> GetDisplayOptionAsync(int idAppUser)
		{
			var result = await _mediaCarouselDAL.GetDisplayOptionAsync(idAppUser);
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

		public async Task<bool> DeleteSlideAsync(int idAppUser, int id)
		{
			// TODO: CLM-16486
			// on deleteSlide action you should make sure you delete image when type === "custom".
			// the image was generated on the FE using "/serviceProxy/awsService/uploadpublicmulti" and send the "imageUrl".
			return await _mediaCarouselDAL.DeleteSlideAsync(idAppUser, id) > 0;
		}

		public async Task<IEnumerable<Slide>> GetListingSlideSettingsAsync(int idAppUser, string idListing)
		{
			var result = await _mediaCarouselDAL.GetListingSlideSettingsAsync(idAppUser, idListing);
			return Mapper.Map<List<Slide>>(result);
		}

		public async Task<int> SetSlideSettingsAsync(int idAppUser, Slide slide)
		{
			var slideInfo = Mapper.Map<SlideInfo>(slide);
			return (await _mediaCarouselDAL.SetSlideSettingsAsync(idAppUser, slideInfo)).ToList().FirstOrDefault();
		}

		public async Task<bool> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo)
		{
			return await _mediaCarouselDAL.SetImageSlideSettingsAsync(idAppUser, id, title, clickThroughLink,
				imageUrl, orderNo) > 0;
		}

		public async Task<bool> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo)
		{
			return await _mediaCarouselDAL.SetVideoSlideSettingsAsync(idAppUser, id, title, clickThroughLink, 
				imageUrl, videoUrl, orderNo) > 0;
		}

		public async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);
			return await _mediaCarouselDAL.SaveSlidesAsync(idAppUser, slidesInfo) > 0;
		}
	}
}
