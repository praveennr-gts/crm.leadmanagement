using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class WebsiteManagementDAL : BaseDataAccessLayer, IWebsiteManagementDAL
	{
		public WebsiteManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public WebsiteManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent, string idAgent = null)
        {
            if (isAgent)
            {
                return await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_HasWebsiteChangedSincePublish", new
                {
                    IdAgent = idAgent
                });
            }

            return await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_HasWebsiteChangedSincePublish", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent, string idAgent = null)
		{
			if(isAgent)
			{
                return await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_IsPaymentCompleted", new
                {
					IdAgent = idAgent
                });
            }

			return await QueryFirstOrDefaultAsync<bool>("usp_CRM_BrokerWebsite_IsPaymentCompleted", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<SyncedToAffinityInfo> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent, string idAgent = null)
        {
            if (isAgent)
            {
                return await QueryFirstOrDefaultAsync<SyncedToAffinityInfo>("usp_CRM_AgentWebsite_MarkWebsiteToBeSyncedToAffinity", 1200, new
                {
                    IdAgent = idAgent
                });
            }

            return await QueryFirstOrDefaultAsync<SyncedToAffinityInfo>("usp_CRM_BrokerWebsite_MarkWebsiteToBeSyncedToAffinity", 1200, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent, string idAgent = null)
        {
            if (isAgent)
            {
                return await QueryFirstOrDefaultAsync<DateTime?>("usp_CRM_AgentWebsite_GetLastPublishDate", new
                {
                    IdAgent = idAgent
                });
            }

            return await QueryFirstOrDefaultAsync<DateTime?>("usp_CRM_BrokerWebsite_GetLastPublishDate", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SaveFooterTextAsync(int idAppUser, string footerText)
			=> await ExecuteAsync("usp_CRM_BrokerWebsite_SaveFooterText", new
			{
				IdAppUser = idAppUser,
				FooterText = footerText
			});

		public async Task<string> GetFooterTextAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsite_GetFooterText", new
			{
				IdAppUser = idAppUser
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

		public async Task<int> SetActiveHomePageTemplateAsync(int idAppUser, string idTemplate)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSetActiveHomePageTemplate", new
			{
				IdAppUser = idAppUser,
				TemplateId = idTemplate
			});

		public async Task<int> RemoveHomePageTemplateAsync(int idAppUser, string idTemplate)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteRemoveHomePageTemplate", new
			{
				IdAppUser = idAppUser,
				TemplateId = idTemplate
			});

		public async Task<StyleGuideInfo> GetStyleGuideAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<StyleGuideInfo>("usp_CRM_BrokerWebsiteGetStyleGuide", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SetStyleGuideAsync(int idAppUser, StyleGuideInfo styleGuide)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteSetStyleGuide", new
			{
				IdAppUser = idAppUser,
				styleGuide.PrimaryColor,
				styleGuide.SecondaryColor,
				styleGuide.TertiaryColor,
				styleGuide.AccentColor,
				styleGuide.PrimaryFont,
				styleGuide.SecondaryFont
			});

        public async Task<bool> IsWebsiteLaunchedAsync(string idAgent)
            => await QueryFirstOrDefaultAsync<bool>("usp_CRM_AgentWebsite_IsWebsiteLaunched", new
            {
                IdAgent = idAgent
            });
    }
}
