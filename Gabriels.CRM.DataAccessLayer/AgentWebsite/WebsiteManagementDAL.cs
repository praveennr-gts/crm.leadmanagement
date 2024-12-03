using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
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

		public async Task<bool> HasWebsiteChangedSincePublish(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_HasWebsiteChangedSincePublish"
				: "usp_CRM_BrokerWebsite_HasWebsiteChangedSincePublish";

			return await QueryFirstOrDefaultAsync<bool>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<bool> IsPaymentCompleted(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_IsPaymentCompleted"
				: "usp_CRM_BrokerWebsite_IsPaymentCompleted";

			return await QueryFirstOrDefaultAsync<bool>(storedProcedure, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<SyncedToAffinityInfo> MarkWebsiteToBeSyncedToAffinity(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_MarkWebsiteToBeSyncedToAffinity"
				: "usp_CRM_BrokerWebsite_MarkWebsiteToBeSyncedToAffinity";

			return await QueryFirstOrDefaultAsync<SyncedToAffinityInfo>(storedProcedure, 40, new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<DateTime?> GetLastPublishDate(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsite_GetLastPublishDate"
				: "usp_CRM_BrokerWebsite_GetLastPublishDate";

			return await QueryFirstOrDefaultAsync<DateTime?>(storedProcedure, new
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

		public async Task<int> GetSSLTicketStatusAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_BrokerWebsite_GetSSLCertificateTicketStatus", new
			{
				IdAppUser = idAppUser
			});
	}
}
