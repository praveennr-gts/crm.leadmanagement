using System;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Leads;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Leads;

namespace Gabriels.CRM.DataAccessLayer.Leads
{
	class LeadsDAL : BaseDataAccessLayer, ILeadsDAL
	{
		public LeadsDAL(IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(queryStatsMessageProvider)
		{
		}

		public async Task<LeadInfo> GetLeadAsync(int idLead)
		{
			return new LeadInfo();
		}

		public async Task<LeadResultInfo> CreateLeadAsync(LeadInfo leadInfo, int idContact, string authenticationToken)
		{
			return await QueryFirstOrDefaultAsync<LeadResultInfo>("usp_CRM_CreateLead",
				new
				{
					AuthenticationToken = authenticationToken,
					IdContact = idContact,
					IdLeadStatus = leadInfo.LeadStatus,
					IdLeadType = leadInfo.LeadType,
					LeadFlag = leadInfo.Flag,
					Comments = leadInfo.Comments
				});
		}

		public async Task UpdateLeadAsync(LeadInfo leadInfo, int idContact, string authenticationToken)
		{
			await ExecuteAsync("usp_CRM_UpdateLead",
				new
				{
					AuthenticationToken = authenticationToken,
					IdLead = leadInfo.IdLead,
					IdContact = idContact,
					IdLeadStatus = leadInfo.LeadStatus,
					IdLeadType = leadInfo.LeadType,
					LeadFlag = leadInfo.Flag,
					Comments = leadInfo.Comments
				});
		}
	}
}
