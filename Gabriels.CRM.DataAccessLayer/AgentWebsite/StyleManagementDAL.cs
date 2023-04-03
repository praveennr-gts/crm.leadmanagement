using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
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
		
		public async Task<string> GetPresets(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<string> GetColorSet(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetColorSet(int idAppUser, string colorSet, ColorSetInfo colorSetLabels)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser", new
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

		public async Task<string> GetFonts(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetFonts(int idAppUser, string fonts)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser", new
			{
				IdAppUser = idAppUser,
				Fonts = fonts
			});
		}
	}
}
