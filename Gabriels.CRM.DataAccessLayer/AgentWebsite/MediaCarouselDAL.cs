using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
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

		public async Task<IEnumerable<SlideInfo>> GetSlidesAsync(int idAppUser, string type)
		{
			if (!string.IsNullOrWhiteSpace(type))
			{
				return await QueryAsync<SlideInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetSlides", new
				{
					IdAppUser = idAppUser,
					Type = type
				});
			}

			return await QueryAsync<SlideInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetSlides", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SlidesActivationAllAsync(int idAppUser, bool activate)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation", new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				All = true
			});
		}

		public async Task<int> SlidesActivationByIdAsync(int idAppUser, bool activate, int id)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation", new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				IdSlide = id
			});
		}

		public async Task<int> SlidesActivationByTabAsync(int idAppUser, bool activate, 
			bool listings, bool neighborhoods, bool custom)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation", new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				Listings = listings,
				Neighborhoods = neighborhoods,
				Custom = custom
			});
		}

		public async Task<int> SetDisplayOptionAsync(int idAppUser, DisplayOptionInfo displayOptionInfo)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption", new
			{
				IdAppUser = idAppUser,
				displayOptionInfo.ActiveMedia,
				displayOptionInfo.Listing,
				displayOptionInfo.Neighborhood,
				displayOptionInfo.Custom,
				displayOptionInfo.AutoActivate,
				displayOptionInfo.AutoUpdateListings,
				displayOptionInfo.UseMediaInRandomOrder,
			});
		}

		public async Task<DisplayOptionInfo> GetDisplayOptionAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<DisplayOptionInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> DeleteSlideAsync(int idAppUser, int idSlide)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide", new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide
			});
		}

		public async Task<object> GetListingSlideSettingsAsync(int idAppUser, string idListing)
		{
			return await QueryAsync<SlideInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings", new
			{
				IdAppUser = idAppUser,
				IdListing = idListing
			});
		}

		public async Task<IEnumerable<int>> SetSlideSettingsAsync(int idAppUser, SlideInfo slideInfo)
		{
			return await QueryAsync<int>("usp_CRM_AgentWebsiteMediaCarousel_SetSlideSettings", new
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
				slideInfo.OrderNo
			});
		}

		public async Task<int> SetImageSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, int orderNo)
		{
			if (id.HasValue)
			{
				return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetImageSlideSettings", new
				{
					IdAppUser = idAppUser,
					IdSlide = id.Value,
					Title = title,
					ClickThroughLink = clickThroughLink,
					ImageUrl = imageUrl,
					OrderNo = orderNo
				});
			}

			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetImageSlideSettings", new
			{
				IdAppUser = idAppUser,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				OrderNo = orderNo
			});
		}

		public async Task<int> SetVideoSlideSettingsAsync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl, int orderNo)
		{
			if (id.HasValue)
			{
				return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings", new
				{
					IdAppUser = idAppUser,
					IdSlide = id.Value,
					Title = title,
					ClickThroughLink = clickThroughLink,
					ImageUrl = imageUrl,
					VideoUrl = videoUrl,
					OrderNo = orderNo
				});
			}

			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings", new
			{
				IdAppUser = idAppUser,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				VideoUrl = videoUrl,
				OrderNo = orderNo
			});
		}

		public async Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SaveSlides", new
			{
				IdAppUser = idAppUser,
				Slides = (slidesInfo ?? new List<SlideInfo>()).AsTableValuedParameter(
					TVPType.Slide, TVPColumnDefinition.Slide)
			});
		}

		public async Task<IEnumerable<LocationInfo>> GetVideoLocationsAsync(int idAppUser)
		{
			return await QueryAsync<LocationInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetVideoLocations", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<IEnumerable<SlideInfo>> GetVideosByLocationAsync(int idAppUser, string idRegion)
		{
			return await QueryAsync<SlideInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetVideoByLocation", new
			{
				IdAppUser = idAppUser,
				IdRegion = idRegion
			});
		}
	}
}
