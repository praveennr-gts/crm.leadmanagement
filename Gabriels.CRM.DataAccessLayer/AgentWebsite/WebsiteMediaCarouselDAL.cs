using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	/// <summary>
	/// The Media Carousel operations shared by both website studios, written once. The two studios
	/// differ only in which family of procedures they call, so each subclass supplies its procedure
	/// prefix and nothing else.
	/// </summary>
	/// <remarks>
	/// Every shared procedure has the same name in both families apart from the prefix -
	/// usp_CRM_AgentWebsiteMediaCarousel_GetSlides and usp_CRM_BrokerWebsiteMediaCarousel_GetSlides,
	/// and so on. If that ever stops being true for one operation, override that one method in the
	/// studio that differs rather than forking the whole class.
	/// </remarks>
	public abstract class WebsiteMediaCarouselDAL : BaseDataAccessLayer, IWebsiteMediaCarouselDAL
	{
		protected WebsiteMediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		protected WebsiteMediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, 
				elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
		}

		/// <summary>"usp_CRM_AgentWebsiteMediaCarousel_" or "usp_CRM_BrokerWebsiteMediaCarousel_".</summary>
		protected abstract string ProcedurePrefix { get; }

		protected string Procedure(string name) => ProcedurePrefix + name;

		// ---- slides ----

		public async Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type)
			=> await QueryAsync<SlideInfo>(Procedure("GetSlides"), new
			{
				IdAppUser = idAppUser,
				Type = !string.IsNullOrWhiteSpace(type) ? type : null
			});

		public async Task<int> DeleteSlideAsync(int idAppUser, int idSlide)
			=> await ExecuteAsync(Procedure("DeleteSlide"), new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide
			});

		public async Task<int> DeleteSlidesAsync(int idAppUser, IEnumerable<int> idSlides)
		{
			var slideIds = (idSlides ?? Enumerable.Empty<int>())
				.Where(idSlide => idSlide > 0)
				.Distinct()
				.Select(idSlide => new SlideIdInfo { IdSlide = idSlide })
				.ToList();

			if (!slideIds.Any())
			{
				return 0;
			}

			// QueryFirstOrDefault rather than Execute: the procedure selects the real deleted count.
			return await QueryFirstOrDefaultAsync<int>(Procedure("DeleteSlides"), new
			{
				IdAppUser = idAppUser,
				IdSlides = slideIds.AsTableValuedParameter(TVPType.SlideId, TVPColumnDefinition.SlideId)
			});
		}

		public async Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo)
			=> await ExecuteAsync(Procedure("SaveSlides"), new
			{
				IdAppUser = idAppUser,
				Slides = (slidesInfo ?? new List<SlideInfo>()).AsTableValuedParameter(
					TVPType.Slide, TVPColumnDefinition.Slide)
			});

		// ---- display option ----

		public async Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<DisplayOptionInfo>(Procedure("GetDisplayOption"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetDisplayOptionAsync(int idAppUser, DisplayOptionInfo displayOptionInfo)
			=> await ExecuteAsync(Procedure("SetDisplayOption"), new
			{
				IdAppUser = idAppUser,
				displayOptionInfo.ActiveMedia,
				displayOptionInfo.Listing,
				displayOptionInfo.Neighborhood,
				displayOptionInfo.Custom,
				displayOptionInfo.AutoActivate,
				displayOptionInfo.AutoUpdateListings,
				displayOptionInfo.UseMediaInRandomOrder,
				displayOptionInfo.ListingSource
			});

		// ---- slide settings ----

		public async Task<IEnumerable<SlideInfo>> GetListingSlideSettingsAsync(int idAppUser, string idListing)
			=> await QueryAsync<SlideInfo>(Procedure("GetListingSlideSettings"), new
			{
				IdAppUser = idAppUser,
				IdListing = idListing
			});

		public async Task<IEnumerable<int>> SetSlideSettingsAsync(int idAppUser, SlideInfo slideInfo)
			=> await QueryAsync<int>(Procedure("SetSlideSettings"), new
			{
				IdAppUser = idAppUser,
				slideInfo.IdSlide,
				slideInfo.IdListing,
				slideInfo.Title,
				slideInfo.Active,
				slideInfo.ClickThroughLink,
				slideInfo.ImageUrl,
				slideInfo.VideoUrl,
				slideInfo.Type,
				slideInfo.OrderNo,
				slideInfo.Location
			});

		public async Task<int> SetImageSlideSettingsAsync(int idAppUser, int? idSlide, string title,
			string clickThroughLink, string imageUrl, int orderNo)
			=> await ExecuteAsync(Procedure("SetImageSlideSettings"), new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				OrderNo = orderNo
			});

		public async Task<int> SetVideoSlideSettingsAsync(int idAppUser, int? idSlide, string title,
			string clickThroughLink, string imageUrl, string videoUrl, int orderNo)
			=> await ExecuteAsync(Procedure("SetVideoSlideSettings"), new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				VideoUrl = videoUrl,
				OrderNo = orderNo
			});

		// ---- video ----

		public async Task<IEnumerable<LocationInfo>> GetVideoLocationsAsync(int idAppUser)
			=> await QueryAsync<LocationInfo>(Procedure("GetVideoLocations"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<IEnumerable<SlideInfo>> GetVideosByLocationAsync(int idAppUser, int idRegion)
			=> await QueryAsync<SlideInfo>(Procedure("GetVideoByLocation"), new
			{
				IdAppUser = idAppUser,
				IdRegion = idRegion
			});

		// ---- auto-activate and feed check ----

		public async Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>(Procedure("GetAutoActivateNewListingSlides"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate)
			=> await ExecuteAsync(Procedure("SetAutoActivateNewListingSlides"), new
			{
				IdAppUser = idAppUser,
				AutoActivate = autoActivate
			});

		public async Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>(Procedure("GetHasNewListingsBeenAdded"), new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetHasNewListingsBeenAddedAsync(int idAppUser, bool hasNewListingsBeenAdded)
			=> await ExecuteAsync(Procedure("SetHasNewListingsBeenAdded"), new
			{
				IdAppUser = idAppUser,
				HasNewListingsBeenAdded = hasNewListingsBeenAdded
			});

		// ---- obsolete - remove in the future builds ----

		[Obsolete]
		public async Task<string> GetFeedListingIdsAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>(Procedure("GetFeedListingIds"), new
			{
				IdAppUser = idAppUser
			});

		[Obsolete]
		public async Task<int> SetFeedListingIdsAsync(int idAppUser, string feedListingIds)
			=> await ExecuteAsync(Procedure("SetFeedListingIds"), new
			{
				IdAppUser = idAppUser,
				FeedListingIds = feedListingIds
			});
	}
}
