using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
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
				IdAppUser = idAppUser,
			});
		}

		public async Task<int> SlidesActivationAllSync(int idAppUser, bool activate)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation", new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				All = true
			});
		}

		public async Task<int> SlidesActivationByIdSync(int idAppUser, bool activate, int id)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation", new
			{
				IdAppUser = idAppUser,
				Activate = activate,
				IdSlide = id
			});
		}

		public async Task<int> SlidesActivationByTabSync(int idAppUser, bool listings, bool neighborhoods, bool custom)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SlidesActivation", new
			{
				IdAppUser = idAppUser,
				Listings = listings,
				Neighborhoods = neighborhoods,
				Custom = custom
			});
		}

		public async Task<int> SetDisplayOptionSync(int idAppUser, string activeMedia, 
			string listing, string neighborhood, string custom)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetDisplayOption", new
			{
				IdAppUser = idAppUser,
				ActiveMedia = activeMedia,
				Listing = listing,
				Neighborhood = neighborhood,
				Custom = custom
			});
		}

		public async Task<DisplayOptionInfo> GetDisplayOptionSync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<DisplayOptionInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetDisplayOption", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> DeleteSlideSync(int idAppUser, int idSlide)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_DeleteSlide", new
			{
				IdAppUser = idAppUser,
				IdSlide = idSlide
			});
		}

		public async Task<object> GetListingSlideSettingsSync(int idAppUser, string idListing)
		{
			return await QueryAsync<SlideInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetListingSlideSettings", new
			{
				IdAppUser = idAppUser,
				IdListing = idListing
			});
		}

		public async Task<int> SetListingSlideSettingsSync(int idAppUser, string idListing, string title, int key)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetListingSlideSettings", new
			{
				IdAppUser = idAppUser,
				IdListing = idListing,
				Title = title,
				Key = key,
				// Type = "listing"
			});
		}

		public async Task<int> SetImageSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetImageSlideSettings", new
			{
				IdAppUser = idAppUser,
				IdSlide = id.HasValue ? (IConvertible)id.Value : DBNull.Value,
				Title = title,
				ClickThroughLink = clickThroughLink,
				// Type = "custom"
			});
		}

		public async Task<int> SetVideoSlideSettingsSync(int idAppUser, int? id, string title, string clickThroughLink,
			string imageUrl, string videoUrl)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SetVideoSlideSettings", new
			{
				IdAppUser = idAppUser,
				IdSlide = id.HasValue ? (IConvertible)id.Value : DBNull.Value,
				Title = title,
				ClickThroughLink = clickThroughLink,
				ImageUrl = imageUrl,
				VideoUrl = videoUrl,
				// Type = "custom"
			});
		}
		
		public async Task<int> SaveSlidesAsync(int idAppUser, IEnumerable<SlideInfo> slidesInfo)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteMediaCarousel_SaveSlides", new
			{
				IdAppUser = idAppUser,
				AgentWebsiteMediaCarousel = (slidesInfo ?? new List<SlideInfo>()).AsTableValuedParameter(
					TVPType.Slide, TVPColumnDefinition.Slide),
			});
		}
	}
}
