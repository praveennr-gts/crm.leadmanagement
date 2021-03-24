using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.DataAccessLayer.Lead
{
	class LeadStatsDAL : BaseDataAccessLayer, ILeadStatsDAL
	{
		public LeadStatsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) 
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<LeadStatsCountInfo>> GetContactStatusCountAsync(int idAppUserContext)
		{
			return await QueryAsync<LeadStatsCountInfo>("usp_Report_GetContactStatusCount", new { IdAppUserContext = idAppUserContext});
		}

		public async Task<IEnumerable<LatestLeadCountInfo>> GetLatestLeadCountAsync(int idAppUserContext, int timeUnit, int idContactStatus = 0, string idAgent = null)
		{
			return await QueryAsync<LatestLeadCountInfo>("usp_Report_GetLastestLeadCount", new
			{
				IdAppUserContext = idAppUserContext,
				TimeUnit = timeUnit,
				IdContactStatus = idContactStatus,
				IdAgent = idAgent
			});
		}

		public async Task<IEnumerable<LeadTypeInfo>> GetLeadTypeAsync(int idAccountGroup, int idAccount)
		{
			return await QueryAsync<LeadTypeInfo>("usp_Configuration_LeadType", new
			{
				IdAccountGroup = idAccountGroup, 
				IdAccount = idAccount
			});
		}

		public async Task<IEnumerable<ActivitySummaryInfo>> GetAgentActivitySummaryAsync(int timeUnit, string idTeam, int idContactStatus, string idAgent, int idAccountGroup, int idAccount)
		{
			return await QueryAsync<ActivitySummaryInfo>("usp_Report_GetAgentActivitySummary", new
			{
				TimeUnit = timeUnit,
				IdTeam = idTeam,
				IdContactStatus = idContactStatus,
				IdAgent = idAgent,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount
			});
		}

		public async Task<IEnumerable<LaunchStatusInfo>> GetCustomerAllStatusAsync()
		{
			return await QueryAsync<LaunchStatusInfo>("usp_Configuration_GTS_CustomerLaunchStatus");
		}

		public async Task<IEnumerable<GTSCustomerLaunchStatusInfo>> GetCustomerStatusByIdAsync(int idLead)
		{
			return await QueryAsync<GTSCustomerLaunchStatusInfo>("usp_GTS_GetCustomerLaunchStatus",
				new {IdLead = idLead});
		}

		public async Task<int> UpdateLaunchStatusAsync(int idLead, int idLaunchStatus, DateTime? dateCreated)
		{
			return await ExecuteAsync("usp_GTS_UpdateCustomerLaunchStatus", new
			{
				IdLead = idLead,
				IdLaunchStatus = idLaunchStatus,
				DateCreated = dateCreated
			});
		}

		public async Task<IEnumerable<LatestLeadMessageInfo>> GetLatestLeadMessageAsync(int idAppUserContext, int recordCount)
		{
			var result =  await QueryAsync<LatestLeadMessageInfo>("usp_CRM_GetLatestLeadMessage", new
			{
				IdAppUserContext = idAppUserContext,
				RecordCount = recordCount + 1
			});

			return result;
		}

		public async Task<IEnumerable<CustomerDocumentTypesInfo>> GetCustomerDocumentTypesAsync()
		{
			return await QueryAsync<CustomerDocumentTypesInfo>("usp_GTS_GetCustomerDocumentType");
		}

		public async Task<int> UpdateContactStatusAsync(int idContact, int idContactStatus, int idAppUserContext, string reason,
			string competitor, string comments)
		{
			return await ExecuteAsync("usp_GTS_UpdateContactStatus", new
			{
				IdContact = idContact,
				IdContactStatus = idContactStatus,
				IdAppUserContext = idAppUserContext,
				Reason = reason,
				Competitor = competitor,
				Comments = comments
			});
		}
	}
}
