using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class StyleManagementDAL : BaseDataAccessLayer, IStyleManagementDAL
	{
		public StyleManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public StyleManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<IEnumerable<FontOptionInfo>> GetFontOptionsAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_GetFonOptionsByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_GetFonOptionsByIdAppUser";
			return await QueryAsync<FontOptionInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<IEnumerable<ColorHeaderStyleInfo>> GetColorHeaderStylesAsync(
			int idAppUser, int? idCollection = null, int? idHeaderStyle = null, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_GetColorHeaderStylesByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_GetColorHeaderStylesByIdAppUser";
			return await QueryAsync<ColorHeaderStyleInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdCollection = idCollection,
				IdHeaderStyle = idHeaderStyle
			});
		}

		public async Task<IEnumerable<ColorCollectionInfo>> GetColorCollectionsAsync(
			int idAppUser, int? idCollection = null, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_GetColorCollectionsByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_GetColorCollectionsByIdAppUser";
			return await QueryAsync<ColorCollectionInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdCollection = idCollection,
			});
		}

		public async Task<IEnumerable<ColorPresetInfo>> GetColorPresetsAsync(int idAppUser, int? idCollection,
			int? idHeaderStyle, bool? isTopPick = null, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_GetPresetsByIdAppUser";
			return await QueryAsync<ColorPresetInfo>(storedProcedure, new
			{
				IdAppUser = idAppUser,
				IdCollection = idCollection,
				IdHeaderStyle = idHeaderStyle,
				IsTopPick = isTopPick
			});
		}

		public async Task<string> GetColorSetAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_GetColorSetByIdAppUser";
			return await QueryFirstOrDefaultAsync<string>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetColorSetAsync(
			int idAppUser, string colorSet, ColorSetInfo colorSetLabels, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_SetColorSetByIdAppUser";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				ColorSet = colorSet,
				colorSetLabels.PrimaryColor,
				colorSetLabels.SecondaryColor,
				colorSetLabels.BackgroundAccent,
				colorSetLabels.SectionTitle,
				colorSetLabels.HeaderText,
				colorSetLabels.HeaderBackground
			});
		}

		public async Task<string> GetFontsAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_GetFontsByIdAppUser";
			return await QueryFirstOrDefaultAsync<string>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetFontsAsync(int idAppUser, string fonts, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser"
				: "usp_CRM_BrokerWebsiteStyle_SetFontsByIdAppUser";
			return await ExecuteAsync(storedProcedure, new
			{
				IdAppUser = idAppUser,
				Fonts = fonts
			});
		}
	}
}
