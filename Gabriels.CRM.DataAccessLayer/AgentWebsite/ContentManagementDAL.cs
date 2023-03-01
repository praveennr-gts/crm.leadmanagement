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
	public class ContentManagementDAL : BaseDataAccessLayer, IContentManagementDAL
	{
		public ContentManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public ContentManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<IEnumerable<SectionInfo>> GetContentSectionsAsync(int idAppUser)
		{
			return await QueryAsync<SectionInfo>("usp_CRM_AgentWebsiteContent_GetContentSections", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetContentSectionsAsync(int idAppUser, List<SectionInfo> sectionInfos)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SetContentSections", new
			{
				IdAppUser = idAppUser,
				Sections = (sectionInfos ?? new List<SectionInfo>()).AsTableValuedParameter(
					TVPType.Section, TVPColumnDefinition.Section)
			});
		}

		public async Task<int> SetContentSectionStatusAsync(int idAppUser, int idSection, bool active)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SetContentSectionStatus", new
			{
				IdAppUser = idAppUser,
				IdSection = idSection,
				Activate = active
			});
		}


		public async Task<IEnumerable<TileInfo>> GetContentCustomTilesAsync(int idAppUser)
		{
			return await QueryAsync<TileInfo>("usp_CRM_AgentWebsiteContent_GetContentCustomTiles", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetContentCustomTilesAsync(int idAppUser, List<TileInfo> tilesInfo)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SetContentCustomTiles", new
			{
				IdAppUser = idAppUser,
				Tiles = (tilesInfo ?? new List<TileInfo>()).AsTableValuedParameter(
					TVPType.Tile, TVPColumnDefinition.Tile)
			});
		}


		public async Task<IEnumerable<WidgetInfo>> GetContentPropertyWidgetsAsync(int idAppUser)
		{
			return await QueryAsync<WidgetInfo>("usp_CRM_AgentWebsiteContent_GetContentPropertyWidgets", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetContentPropertyWidgets(int idAppUser, List<WidgetInfo> widgetsInfo)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SetContentPropertyWidgets", new
			{
				IdAppUser = idAppUser,
				Widgets = (widgetsInfo ?? new List<WidgetInfo>()).AsTableValuedParameter(
					TVPType.Widget, TVPColumnDefinition.Widget)
			});
		}


		public async Task<IEnumerable<CustomContentInfo>> GetCustomContentAsync(int idAppUser, int? contentId)
		{
			if (contentId.HasValue)
			{
				return await QueryAsync<CustomContentInfo>("usp_CRM_AgentWebsiteNavigation_GetCustomContent", new
				{
					IdAppUser = idAppUser,
					ContentId = contentId
				});
			}

			return await QueryAsync<CustomContentInfo>("usp_CRM_AgentWebsiteNavigation_GetCustomContent", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SaveCustomContentAsync(int idAppUser, List<CustomContentInfo> customContentInfos)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SaveCustomContent", new
			{
				IdAppUser = idAppUser,
				CustomContent = (customContentInfos ?? new List<CustomContentInfo>()).AsTableValuedParameter(
					TVPType.CustomContent, TVPColumnDefinition.CustomContentType)
			});
		}

		public async Task<int> SaveCustomContentStatusAsync(int idAppUser, CustomContentInfo customContentInfo)
		{
			var list = new List<CustomContentInfo>();
			if (customContentInfo == null)
			{
				return -1;
			}

			list.Add(customContentInfo);
			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SaveCustomContent", new
			{
				IdAppUser = idAppUser,
				CustomContent = list.AsTableValuedParameter(TVPType.CustomContent, TVPColumnDefinition.CustomContentType)
			});
		}
	}
}
