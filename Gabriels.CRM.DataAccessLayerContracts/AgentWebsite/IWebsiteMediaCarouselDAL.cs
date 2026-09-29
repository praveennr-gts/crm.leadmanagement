using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	/// <summary>
	/// The Media Carousel operations every website studio has. Two implementations exist, one per
	/// studio, and the business layer picks which to call - this interface is how it does so
	/// without knowing which it holds.
	/// </summary>
	/// <remarks>
	/// The two studios:
	///   IAgentWebsiteMediaCarouselDAL  - usp_CRM_AgentWebsiteMediaCarousel_* procedures. For an
	///                                    agent, their own carousel; for a broker, the brokerage's
	///                                    DEFAULT AGENT carousel (the procedures route a broker id
	///                                    to AgentWebsiteMediaCarousel_Slides_ByIdWebsite themselves).
	///   IBrokerWebsiteMediaCarouselDAL - usp_CRM_BrokerWebsiteMediaCarousel_* procedures: the
	///                                    brokerage's own website.
	/// </remarks>
	public interface IWebsiteMediaCarouselDAL
	{

		// ---- slides ----
		// No activation method: usp_CRM_*MediaCarousel_SlidesActivation only flips Active and knows
		// nothing about OrderNo. Activation is a business-layer operation written through SaveSlides.

		Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type);

		/// <summary>
		/// The same rows as GetSlidesAsync, with no side effects. The broker studio's GetSlides
		/// procedure marks the brokerage's trial period as visited; this read does not. For callers
		/// that are not a person opening the website - the nightly sync.
		/// </summary>
		/// <param name="idAppUser">The user whose carousel is read.</param>
		/// <param name="type">The slide type to read; null or empty reads every type.</param>
		/// <returns>The carousel's slide rows.</returns>
		Task<IEnumerable<SlideInfo>> GetSlidesReadOnlyAsync(int idAppUser, string type);

		Task<int> DeleteSlideAsync(int idAppUser, int idSlide);

		/// <summary>
		/// Deletes several slides in one call: one owner-checked delete, one OrderNo renumbering, one
		/// change-log row. Returns how many were actually deleted - unlike the single-slide delete,
		/// whose return value sums every statement in the procedure.
		/// </summary>
		Task<int> DeleteSlidesAsync(int idAppUser, IEnumerable<int> idSlides);

		Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo);

		// ---- display option ----

		Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser);

		Task<int> SetDisplayOptionAsync(int idAppUser, DisplayOptionInfo displayOptionInfo);

		// ---- slide settings ----

		Task<IEnumerable<SlideInfo>> GetListingSlideSettingsAsync(int idAppUser, string idListing);

		Task<IEnumerable<int>> SetSlideSettingsAsync(int idAppUser, SlideInfo slideInfo);

		// ---- video ----

		Task<IEnumerable<LocationInfo>> GetVideoLocationsAsync(int idAppUser);

		Task<IEnumerable<SlideInfo>> GetVideosByLocationAsync(int idAppUser, int idRegion);

		// ---- auto-activate and feed check ----
		// Same contract in both studios. The agent studio's procedures keep the flag on
		// AgentWebsiteMediaCarousel_DisplayOption; the broker studio's on
		// BrokerWebsiteMediaCarousel_Settings, keyed by the website the user resolves to.

		Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser);

		Task<int> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate);

		Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser);

		Task<int> SetHasNewListingsBeenAddedAsync(int idAppUser, bool status);

		[Obsolete]
		Task<string> GetFeedListingIdsAsync(int idAppUser);

		[Obsolete]
		Task<int> SetFeedListingIdsAsync(int idAppUser, string feedListingIds);
	}
}
