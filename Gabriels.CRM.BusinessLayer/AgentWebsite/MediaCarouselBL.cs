using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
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

		public MediaCarouselBL(IMediaCarouselDAL mediaCarouselDAL)
		{
			_mediaCarouselDAL = mediaCarouselDAL;
		}

		public async Task<IEnumerable<Slide>> GetSlidesAsync(int idAppUser, string type = null)
		{
			var result = await _mediaCarouselDAL.GetSlidesAsync(idAppUser, type);
			return Mapper.Map<IEnumerable<Slide>>(result);
		}

		public async Task<bool> SlidesActivationSync(int idAppUser, int? id,
			bool? all, bool listings, bool neighborhoods, bool custom, bool activate)
		{
			if (id.HasValue)
			{
				return await _mediaCarouselDAL.SlidesActivationByIdSync(idAppUser, activate, id.Value) > 0;
			}
			else if (all.HasValue)
			{
				return await _mediaCarouselDAL.SlidesActivationAllSync(idAppUser, activate) > 0;
			}

			return await _mediaCarouselDAL.SlidesActivationByTabSync(idAppUser, activate,
				listings, neighborhoods, custom) > 0;
		}

		public async Task<bool> ReorderSlidesSync(int idAppUser, int id, int index)
		{
			var slides = (await GetSlidesAsync(idAppUser)).ToList();

			if (id <= 0 || index < 0 || !slides.Any())
			{
				return false;
			}

			var reorderedSlide = slides.FirstOrDefault(slide => slide.IdSlide == id);
			if (reorderedSlide == null)
			{
				return false;
			}

			if (reorderedSlide.OrderNo == index)
			{
				return true;
			}

			var orderedSlides = slides.Where(s => s.Type == reorderedSlide.Type).OrderBy(s => s.OrderNo).ToArray();
			if (index < reorderedSlide.OrderNo)
			{
				for (var i = index; i < reorderedSlide.OrderNo; i++)
				{
					orderedSlides[i].OrderNo++;
				}
			}
			else
			{
				for (var i = reorderedSlide.OrderNo + 1; i <= index; i++)
				{
					orderedSlides[i].OrderNo--;
				}
			}

			reorderedSlide.OrderNo = index;
			return await SaveSlidesAsync(idAppUser, orderedSlides.ToList());
		}

		public async Task<bool> SetDisplayOptionSync(int idAppUser, string activeMedia, 
			string listing, string neighborhood, string custom)
		{
			return await _mediaCarouselDAL.SetDisplayOptionSync(idAppUser, activeMedia, 
				       listing, neighborhood, custom) > 0;
		}

		public async Task<DisplayOption> GetDisplayOptionSync(int idAppUser)
		{
			var result = await _mediaCarouselDAL.GetDisplayOptionSync(idAppUser);
			var savedDisplayOption = Mapper.Map<DisplayOption>(result);

			var currentDisplayOption = new DisplayOption();

			if (!string.IsNullOrWhiteSpace(savedDisplayOption?.ActiveMedia))
			{
				currentDisplayOption.ActiveMedia = savedDisplayOption.ActiveMedia;
			}
			if (!string.IsNullOrWhiteSpace(savedDisplayOption?.Listing))
			{
				currentDisplayOption.Listing = savedDisplayOption.Listing;
			}
			if (!string.IsNullOrWhiteSpace(savedDisplayOption?.Neighborhood))
			{
				currentDisplayOption.Neighborhood = savedDisplayOption.Neighborhood;
			}
			if (!string.IsNullOrWhiteSpace(savedDisplayOption?.Custom))
			{
				currentDisplayOption.Custom = savedDisplayOption.Custom;
			}

			return currentDisplayOption;
		}

		public async Task<bool> DeleteSlideSync(int idAppUser, int id)
		{
			// TODO: CLM-16486
			// on deleteSlide action you should make sure you delete image when type === "custom".
			// the image was generated on the FE using "/serviceProxy/awsService/uploadpublicmulti" and send the "imageUrl".
			return await _mediaCarouselDAL.DeleteSlideSync(idAppUser, id) > 0;
		}

		public async Task<IEnumerable<Slide>> GetListingSlideSettingsSync(int idAppUser, string idListing)
		{
			var result = await _mediaCarouselDAL.GetListingSlideSettingsSync(idAppUser, idListing);
			return Mapper.Map<List<Slide>>(result);
		}

		public async Task<bool> SetListingSlideSettingsSync(int idAppUser, string idListing, string title, int orderNo)
		{
			return await _mediaCarouselDAL.SetListingSlideSettingsSync(idAppUser, idListing, title, orderNo) > 0;
		}

		public async Task<bool> SetImageSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo)
		{
			return await _mediaCarouselDAL.SetImageSlideSettingsSync(idAppUser, id, title, clickThroughLink,
				imageUrl, orderNo) > 0;
		}

		public async Task<bool> SetVideoSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo)
		{
			return await _mediaCarouselDAL.SetVideoSlideSettingsSync(idAppUser, id, title, clickThroughLink, 
				imageUrl, videoUrl, orderNo) > 0;
		}

		public async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);
			return await _mediaCarouselDAL.SaveSlidesAsync(idAppUser, slidesInfo) > 0;
		}
	}
}
