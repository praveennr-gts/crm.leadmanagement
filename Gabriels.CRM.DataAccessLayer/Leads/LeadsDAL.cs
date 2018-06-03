using System;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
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

		public async Task<LeadInfo> GetLeadAsync(int idLead, string authenticationToken)
		{
			var tuple = await QueryMultipleAsync<LeadInfo, ContactTypeInfo, ContactPhoneInfo, ContactEmailInfo, ContactAddressInfo, ContactListingInfo, ContactFamilyMemberInfo, ContactCompanyInfo>("usp_CRM_GetSavedLeadById", new { IdLead = idLead, AuthenticationToken = authenticationToken });

			var result = tuple.Item1.FirstOrDefault();

			if (result == null) return null;

			result.ContactTypes = tuple.Item2.ToList();
			result.Phones = tuple.Item3.ToList();
			result.Emails = tuple.Item4.ToList();
			result.Addresses = tuple.Item5.ToList();
			result.Listings = tuple.Item6.ToList();
			result.FamilyMembers = tuple.Item7.Item1.ToList();
			result.Company = tuple.Item7.Item2.FirstOrDefault();

			return result;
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
