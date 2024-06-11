using System;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Windows.Documents;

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

		public async Task<IEnumerable<SectionInfo>> GetContentSectionsAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_GetContentSections"
				: "usp_CRM_BrokerWebsiteContent_GetContentSections";
			return await QueryAsync<SectionInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetContentSectionsAsync(
			int idAppUser, List<SectionInfo> sectionInfos, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_SetContentSections"
				: "usp_CRM_BrokerWebsiteContent_SetContentSections";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Sections = (sectionInfos ?? new List<SectionInfo>()).AsTableValuedParameter(
					TVPType.Section, TVPColumnDefinition.Section)
			});
		}

		public async Task<int> SetContentSectionStatusAsync(
			int idAppUser, int idSection, bool active, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_SetContentSectionStatus"
				: "usp_CRM_BrokerWebsiteContent_SetContentSectionStatus";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdSection = idSection,
				Activate = active
			});
		}


		public async Task<IEnumerable<TileInfo>> GetContentCustomTilesAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_GetContentCustomTiles"
				: "usp_CRM_BrokerWebsiteContent_GetContentCustomTiles";
			return await QueryAsync<TileInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetContentCustomTilesAsync(int idAppUser, List<TileInfo> tilesInfo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_SetContentCustomTiles"
				: "usp_CRM_BrokerWebsiteContent_SetContentCustomTiles";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Tiles = (tilesInfo ?? new List<TileInfo>()).AsTableValuedParameter(
					TVPType.Tile, TVPColumnDefinition.Tile)
			});
		}


		public async Task<IEnumerable<WidgetInfo>> GetContentPropertyWidgetsAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_GetContentPropertyWidgets"
				: "usp_CRM_BrokerWebsiteContent_GetContentPropertyWidgets";
			return await QueryAsync<WidgetInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetContentPropertyWidgets(
			int idAppUser, List<WidgetInfo> widgetsInfo, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_SetContentPropertyWidgets"
				: "usp_CRM_BrokerWebsiteContent_SetContentPropertyWidgets";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Widgets = (widgetsInfo ?? new List<WidgetInfo>()).AsTableValuedParameter(
					TVPType.Widget, TVPColumnDefinition.Widget)
			});
		}


		public async Task<IEnumerable<CustomContentInfo>> GetCustomContentAsync(
			int idAppUser, int? contentId, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteNavigation_GetCustomContent"
				: "usp_CRM_BrokerWebsiteNavigation_GetCustomContent";

			if (contentId.HasValue)
			{
				return await QueryAsync<CustomContentInfo>(storedProcedure, new
				{
					IdAppUser = idAppUser,
					ContentId = contentId
				});
			}

			return await QueryAsync<CustomContentInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SaveCustomContentAsync(
			int idAppUser, List<CustomContentInfo> customContentInfos, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_SaveCustomContent"
				: "usp_CRM_BrokerWebsiteContent_SaveCustomContent";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				CustomContent = (customContentInfos ?? new List<CustomContentInfo>()).AsTableValuedParameter(
					TVPType.CustomContent, TVPColumnDefinition.CustomContentType)
			});
		}

		public async Task<int> SaveCustomContentStatusAsync(
			int idAppUser, CustomContentInfo customContentInfo, bool isAgent = true)
		{
			var list = new List<CustomContentInfo>();
			if (customContentInfo == null)
			{
				return -1;
			}

			list.Add(customContentInfo);
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_SaveCustomContent"
				: "usp_CRM_BrokerWebsiteContent_SaveCustomContent";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				CustomContent = list.AsTableValuedParameter(
					TVPType.CustomContent, TVPColumnDefinition.CustomContentType)
			});
		}

		public async Task<AboutUsInfo> GetAboutUsAsync(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<AboutUsInfo>("usp_CRM_BrokerWebsiteContent_GetAboutUs", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetAboutUsAsync(int idAppUser, AboutUsInfo aboutUsInfo)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteContent_SaveAboutUs", new
			{
				IdAppUser = idAppUser,
				aboutUsInfo.Title,
				aboutUsInfo.Text,
				aboutUsInfo.BackGroundImageURL
			});
	}
}
