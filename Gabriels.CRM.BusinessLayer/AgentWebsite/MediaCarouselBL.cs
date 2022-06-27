using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class MediaCarouselBL : BaseBL, IMediaCarouselBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IMediaCarouselDAL _mediaCarouselDAL;

		public MediaCarouselBL(IMediaCarouselDAL mediaCarouselDAL, IApplicationUserProvider applicationUserProvider)
		{
			_mediaCarouselDAL = mediaCarouselDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<IEnumerable<Slide>> GetSlidesAsync(int idAppUser, string type = null)
		{
			var result = await _mediaCarouselDAL.GetSlidesAsync(idAppUser, type);
			return Mapper.Map<IEnumerable<Slide>>(result);
		}

		public async Task<bool> SlidesActivationSync(int idAppUser, int? id, bool? all, bool listings,
			bool neighborhoods, bool custom, bool activate)
		{
			if (id.HasValue)
			{
				return await _mediaCarouselDAL.SlidesActivationByIdSync(idAppUser, activate, id.Value) > 0;
			}
			else if (all.HasValue)
			{
				return await _mediaCarouselDAL.SlidesActivationAllSync(idAppUser, activate) > 0;
			}

			return await _mediaCarouselDAL.SlidesActivationByTabSync(idAppUser, activate, listings, neighborhoods,
				custom) > 0;
		}

		public async Task<bool> ReorderSlidesSync(int idAppUser, int id, int index)
		{
			var slides = (await GetSlidesAsync(idAppUser)).ToList();

			if (id <= 0 || index < 0 || !slides.Any())
			{
				return false;
			}

			var reorderedSlide = slides.FirstOrDefault(s => s.Id == id);
			if (reorderedSlide == null)
			{
				return false;
			}

			if (reorderedSlide.Key == index)
			{
				return true;
			}

			var orderedSlides = slides.Where(s => s.Type == reorderedSlide.Type).OrderBy(s => s.Key).ToArray();
			if (index < reorderedSlide.Key)
			{
				for (var i = reorderedSlide.Key - 1; i >= index; i--)
				{
					orderedSlides[i].Key++;
				}
			}
			else
			{
				for (var i = reorderedSlide.Key + 1; i <= index; i++)
				{
					orderedSlides[i].Key--;
				}
			}

			reorderedSlide.Key = index;

			return await SaveSlidesAsync(idAppUser, orderedSlides.ToList());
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
		public async Task<object> DisplaySlidesSync(int idAppUser, string activeMedia, string listing,
			string neighborhood, string custom)
		{
			return await _mediaCarouselDAL.DisplaySlidesSync(idAppUser, activeMedia, listing, neighborhood, custom);
		}

		public async Task<bool> DeleteSlideSync(int idAppUser, int id)
		{
			return await _mediaCarouselDAL.DeleteSlideSync(idAppUser, id) > 0;
		}

		public async Task<IEnumerable<Slide>> GetSlideSettingsSync(int idAppUser, string idListing)
		{
			var result = await _mediaCarouselDAL.GetSlideSettingsSync(idAppUser, idListing);
			return Mapper.Map<List<Slide>>(result);
		}

		public async Task<bool> SetSlideSettingsSync(int idAppUser, string idListing, string title, int key)
		{
			return await _mediaCarouselDAL.SetSlideSettingsSync(idAppUser, idListing, title, key) > 0;
		}

		public async Task<bool> SetImageSettingsSync(int idAppUser, int? id, string title, string clickThroughLink)
		{
			return await _mediaCarouselDAL.SetImageSettingsSync(idAppUser, id, title, clickThroughLink) > 0;
		}

		public async Task<bool> SetVideoSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl)
		{
			return await _mediaCarouselDAL.SetVideoSettingsSync(idAppUser, id, title, clickThroughLink, imageUrl,
				videoUrl) > 0;
		}

		public async Task<bool> SaveSlidesAsync(int idAppUser, IEnumerable<Slide> slides)
		{
			var slidesInfo = Mapper.Map<List<SlideInfo>>(slides);
			return await _mediaCarouselDAL.SaveSlidesAsync(idAppUser, slidesInfo) > 0;
		}
	}
}
