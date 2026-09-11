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
	public class MediaCarouselDAL : BaseDataAccessLayer, IMediaCarouselDAL
	{
		public MediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public MediaCarouselDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_GetSlides"
				: "usp_CRM_BrokerWebsiteMediaCarousel_GetSlides";
			return await QueryAsync<SlideInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Type = !string.IsNullOrWhiteSpace(type) ? type : null
			});
		}

		public async Task<int> SlidesActivationAllAsync(int idAppUser, bool activate, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SlidesActivation";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				All = true
			});
		}

		public async Task<int> SlidesActivationByIdAsync(int idAppUser, bool activate, int idSlide, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SlidesActivation";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				IdSlide = idSlide
			});
		}

		public async Task<int> SlidesActivationByTabAsync(int idAppUser, bool activate, bool listings,
			bool neighborhoods, bool custom, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SlidesActivation";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				Listings = listings,
				Neighborhoods = neighborhoods,
				Custom = custom
			});
		}

		/// ListingSource rides on the display option rather than getting its own pair of procedures - it is carousel configuration,
		/// it sits beside AutoActivate and UseMediaInRandomOrder, and the sync already reads that row.
		/// So there is exactly one DAL change: the parameter object in SetDisplayOptionAsync has to carry the new column, or the value is silently dropped on the way to SQL.
		public async Task<int> SetDisplayOptionAsync(
			int idAppUser, DisplayOptionInfo displayOptionInfo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SetDisplayOption";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				displayOptionInfo.ActiveMedia,
				displayOptionInfo.Listing,
				displayOptionInfo.Neighborhood,
				displayOptionInfo.Custom,
				displayOptionInfo.AutoActivate,
				displayOptionInfo.AutoUpdateListings,
				displayOptionInfo.UseMediaInRandomOrder,
				displayOptionInfo.ListingSource, // NEW
			});
		}

		public async Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption"
				: "usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption";
			return await QueryFirstOrDefaultAsync<DisplayOptionInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> DeleteSlideAsync(int idAppUser, int idSlide, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide"
				: "usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlide";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide
			});
		}

		public async Task<int> DeleteSlidesAsync(int idAppUser, IEnumerable<int> idSlides, bool isAgent = true)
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

			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_DeleteSlides"
				: "usp_CRM_BrokerWebsiteMediaCarousel_DeleteSlides";

			// QueryFirstOrDefault rather than Execute: the procedure selects the real deleted count.
			return await QueryFirstOrDefaultAsync<int>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdSlides = slideIds.AsTableValuedParameter(TVPType.SlideId, TVPColumnDefinition.SlideId)
			});
		}

		public async Task<IEnumerable<SlideInfo>> GetListingSlideSettingsAsync(
			int idAppUser, string idListing, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings"
				: "usp_CRM_BrokerWebsiteMediaCarousel_GetListingSlideSettings";
			return await QueryAsync<SlideInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdListing = idListing
			});
		}

		public async Task<IEnumerable<int>> SetSlideSettingsAsync(
			int idAppUser, SlideInfo slideInfo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SetSlideSettings";
			return await QueryAsync<int>(storedProcedure, new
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
		}

		public async Task<int> SetImageSlideSettingsAsync(int idAppUser, int? idSlide, string title,
			string clickThroughLink, string imageUrl, int orderNo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SetImageSlideSettings"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SetImageSlideSettings";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				OrderNo = orderNo
			});
		}

		public async Task<int> SetVideoSlideSettingsAsync(int idAppUser, int? idSlide, string title,
			string clickThroughLink, string imageUrl, string videoUrl, int orderNo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SetVideoSlideSettings";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				VideoUrl = videoUrl,
				OrderNo = orderNo
			});
		}

		public async Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_SaveSlides"
				: "usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Slides = (slidesInfo ?? new List<SlideInfo>()).AsTableValuedParameter(
					TVPType.Slide, TVPColumnDefinition.Slide)
			});
		}

		public async Task<IEnumerable<LocationInfo>> GetVideoLocationsAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_GetVideoLocations"
				: "usp_CRM_BrokerWebsiteMediaCarousel_GetVideoLocations";
			return await QueryAsync<LocationInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<IEnumerable<SlideInfo>> GetVideosByLocationAsync(
			int idAppUser, int idRegion, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteMediaCarousel_GetVideoByLocation"
				: "usp_CRM_BrokerWebsiteMediaCarousel_GetVideoByLocation";
			return await QueryAsync<SlideInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdRegion = idRegion
			});
		}

		public async Task<bool> GetAutoActivateNewListingSlidesAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>(
				"usp_CRM_BrokerWebsiteMediaCarousel_GetAutoActivateNewListingSlides", new
				{
					IdAppUser = idAppUser
				});

		public async Task<int> SetAutoActivateNewListingSlidesAsync(int idAppUser, bool autoActivate)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteMediaCarousel_SetAutoActivateNewListingSlides", new
			{
				IdAppUser = idAppUser,
				AutoActivate = autoActivate
			});

		[Obsolete]
		public async Task<string> GetFeedListingIdsAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteMediaCarousel_GetFeedListingIds", new
			{
				IdAppUser = idAppUser
			});

		[Obsolete]
		public async Task<int> SetFeedListingIdsAsync(int idAppUser, string feedListingIds)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteMediaCarousel_SetFeedListingIds", new
			{
				IdAppUser = idAppUser,
				FeedListingIds = feedListingIds
			});

		public async Task<bool> GetHasNewListingsBeenAddedAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<bool>(
				"usp_CRM_BrokerWebsiteMediaCarousel_GetHasNewListingsBeenAdded", new
				{
					IdAppUser = idAppUser
				});

		public async Task<int> SetHasNewListingsBeenAddedAsync(int idAppUser, bool hasNewListingsBeenAdded)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteMediaCarousel_SetHasNewListingsBeenAdded", new
			{
				IdAppUser = idAppUser,
				HasNewListingsBeenAdded = hasNewListingsBeenAdded
			});

		public async Task<DateTime?> GetLastFeedListingIdsCheckUtcAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<DateTime?>(
				"usp_CRM_BrokerWebsiteMediaCarousel_GetLastFeedListingCheckUtc", new
				{
					IdAppUser = idAppUser
				});

		public async Task<int> SetLastFeedListingIdsCheckUtcAsync(int idAppUser, DateTime utcNow)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteMediaCarousel_SetLastFeedListingIdsCheckUtc", new
			{
				IdAppUser = idAppUser,
				LastFeedListingIdsCheckUtc = utcNow
			});
	}
}
