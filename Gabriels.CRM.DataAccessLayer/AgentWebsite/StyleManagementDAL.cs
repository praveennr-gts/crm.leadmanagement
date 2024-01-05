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

		public async Task<IEnumerable<FontOptionInfo>> GetFontOptionsAsync(int idAppUser)
			=> await QueryAsync<FontOptionInfo>("usp_CRM_AgentWebsiteStyle_GetFonOptionsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});

		public async Task<IEnumerable<ColorHeaderStyleInfo>> GetColorHeaderStylesAsync(int idAppUser, int? idCollection = null, int? idHeaderStyle = null)
			=> await QueryAsync<ColorHeaderStyleInfo>("usp_CRM_AgentWebsiteStyle_GetColorHeaderStylesByIdAppUser", new
			{
				IdAppUser = idAppUser,
				IdCollection = idCollection,
				IdHeaderStyle = idHeaderStyle
			});

		public async Task<IEnumerable<ColorCollectionInfo>> GetColorCollectionsAsync(int idAppUser, int? idCollection = null)
			=> await QueryAsync<ColorCollectionInfo>("usp_CRM_AgentWebsiteStyle_GetColorCollectionsByIdAppUser", new
			{
				IdAppUser = idAppUser,
				IdCollection = idCollection,
			});
		
		public async Task<IEnumerable<ColorPresetInfo>> GetColorPresetsAsync(int idAppUser, int? idCollection, int? idHeaderStyle, bool? isTopPick = null)
			=> await QueryAsync<ColorPresetInfo>("usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser", new
			{
				IdAppUser = idAppUser,
				IdCollection = idCollection,
				IdHeaderStyle = idHeaderStyle,
				IsTopPick = isTopPick
			});

		public async Task<string> GetColorSetAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetColorSetAsync(int idAppUser, string colorSet, ColorSetInfo colorSetLabels)
			=> await ExecuteAsync("usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser", new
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

		public async Task<string> GetFontsAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetFontsAsync(int idAppUser, string fonts)
			=> await ExecuteAsync("usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser", new
			{
				IdAppUser = idAppUser,
				Fonts = fonts
			});
	}
}
