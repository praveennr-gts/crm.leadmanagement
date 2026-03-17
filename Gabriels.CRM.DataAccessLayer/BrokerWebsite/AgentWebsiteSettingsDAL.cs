using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.BrokerWebsite
{
	public class AgentWebsiteSettingsDAL : BaseDataAccessLayer, IAgentWebsiteSettingsDAL
	{
		public AgentWebsiteSettingsDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<string> GetDefaultPayloadAsync()
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_AgentWebsiteDefaultPayloadToAffinity");

		public async Task<int> ActivateAsync(int idWebsite, string idAgent, bool isTeam)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_AgentWebsiteActivation", new
			{
				IdWebsite = idWebsite,
				IdAgent = idAgent,
				IsTeam = isTeam
			});

		public async Task<int> DeActivateAsync(int idWebsite, string idAgent)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_AgentWebsiteDeActivation", new
			{
				IdWebsite = idWebsite,
				IdAgent = idAgent
			});

		public async Task<AgentWebsitePlanDataInfo> GetAgentWebsitePlanByIdAgentAsync(string idAgent)
			=> await QueryFirstOrDefaultAsync<AgentWebsitePlanDataInfo>("usp_CRM_AgentWebsite_GetPlanByIdAgent", new
			{
				IdAgent = idAgent
			});

		public async Task<IEnumerable<TemplateInfo>> GetHomePageTemplatesAsync(int idAppUser, int? idCategory)
			=> await QueryAsync<TemplateInfo>("usp_CRM_BrokerWebsiteGetHomePageTemplates", new
			{
				IdAppUser = idAppUser,
				IdCategory = idCategory
			});

		public async Task<TemplateInfo> GetHomePageTemplateByIdAsync(int idTemplate)
			=> await QueryFirstOrDefaultAsync<TemplateInfo>("usp_CRM_BrokerWebsiteGetHomePageTemplateById", new
			{
				TemplateId = idTemplate
			});

		public async Task<int> SaveHomePageTemplateAsync(int idAppUser, TemplateInfo template)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_BrokerWebsiteSaveHomePageTemplate", new
			{
				IdAppUser = idAppUser,
				template.TemplateId,
				template.PrimaryColor,
				template.SecondaryColor,
				template.TertiaryColor,
				template.AccentColor,
				template.PrimaryFont,
				template.SecondaryFont,
				template.IdCategory,
				template.Title,
				template.IsCurrentTemplate,
				template.Sections,
				template.PreviewImage
			});

		public async Task<int> SetActiveHomePageTemplateAsync(int idAppUser, int idTemplate)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSetActiveHomePageTemplate", new
			{
				IdAppUser = idAppUser,
				TemplateId = idTemplate
			});

		public async Task<int> RemoveHomePageTemplateAsync(int idAppUser, int idTemplate)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteRemoveHomePageTemplate", new
			{
				IdAppUser = idAppUser,
				TemplateId = idTemplate
			});

		public async Task<TemplateInfo> GetHomePageActiveTemplateAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<TemplateInfo>("usp_CRM_AgentWebsiteGetHomePageActiveTemplate", new
			{
				IdAppUser = idAppUser
			});


		public async Task<string> GenerateTemporaryImpersonationTokenAsync(int idAppUser, string idAgent)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_GenerateTemporaryImpersonationToken", new
			{
				BrokerIdAppUser = idAppUser,
				IdAgent = idAgent
			});
	}
}
