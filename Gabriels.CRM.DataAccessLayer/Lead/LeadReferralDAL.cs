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
	class LeadReferralDAL : BaseDataAccessLayer, ILeadReferralDAL
	{
		public LeadReferralDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) 
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<LeadReferralSourcesInfo>> GetLeadReferralSourcesAsync()
		{
			return await QueryAsync<LeadReferralSourcesInfo>(
				"usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", new { Type = 1 });
		}

		public async Task<IEnumerable<LeadReferralCategoryInfo>> GetLeadReferralCategoryAsync()
		{
			return await QueryAsync<LeadReferralCategoryInfo>(
				"usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", new { Type = 4 });
		}

		public async Task<IEnumerable<LeadReferralStatusInfo>> GetContactReferralStatusAsync()
		{
			return await QueryAsync<LeadReferralStatusInfo>(
				"usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", new { Type = 3 });
		}

		public async Task<IEnumerable<LeadReferralAgentsInfo>> GetLeadReferralAgentsAsync()
		{
			return await QueryAsync<LeadReferralAgentsInfo>(
				"usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories", new { Type = 2 });
		}

		public async Task<int> DeleteLeadReferralAsync(int idReferral, int idAppUser)
		{
			return await ExecuteAsync("usp_CRM_DeleteLeadReferralById", new
			{
				IdReferral = idReferral,
				IdAppUser = idAppUser
			});
		}

		public async Task<IEnumerable<LeadReferralInfo>> GetLeadReferralsAsync(int idAppUser, int referralType, DateTime? start = null, DateTime? end = null, string service = null, int recordsFrom = 0,
			int? recordsTo = null, string searchTerm = null, string orderBy = "Date", bool orderAscending = true)
		{
			return await QueryAsync<LeadReferralInfo>("usp_CRM_GetLeadReferrals", new
			{
				IdAppUser = idAppUser,
				ReferralType = referralType,
				StartDate = start,
				EndDate = end,
				Service = service,
				RecordsFrom = recordsFrom + 1,
				RecordsTo = recordsTo,
				SearchTerm = string.IsNullOrEmpty(searchTerm) ? null : searchTerm,
				OrderBy = string.IsNullOrEmpty(orderBy) ? null : orderBy,
				OrderAscending = orderAscending
			});
		}

		public async Task<IEnumerable<LeadReferralInfo>> GetLeadReferralInfoAsync(int idAppUser, int idReferral)
		{
			return await QueryAsync<LeadReferralInfo>("usp_CRM_GetLeadReferralsById", new
			{
				IdReferral = idReferral,
				IdAppUser = idAppUser
			});
		}

		public async Task<int> AddLeadReferralInfoAsync(string date, string referralSource, string referringAgent, string receivingBroker,
			string brokerContact, string phoneNo, string clientName, string clientPhoneNo, string service, string address, string category, decimal? agentFee,
			string followUp, decimal? referralDueOut, string notes, string status, decimal? contractPrice, string closingDate, decimal? salePrice, decimal? actionCommission,
			decimal? referralReceived, decimal? referralPaidOut, string property, decimal? paidToCartus, decimal? paidToAgent, string checkMailed, int? referralType,
			string idAgent, int? registered)
		{
			return await ExecuteAsync("usp_CRM_AddLeadReferral", new
			{
				Date = date,
				ReferralSource = referralSource,
				ReferringAgent = referringAgent,
				ReceivingBroker = receivingBroker,
				BrokerContact = brokerContact,
				PhoneNo = phoneNo,
				ClientName = clientName,
 				ClientPhoneNo = clientPhoneNo,
				Service = service,
				Address = address,
				Category = category,
				AgentFee = agentFee,
				FollowUp = followUp,
				ReferralDueOut = referralDueOut,
				Notes = notes,
				Status = status,
				ContractPrice = contractPrice,
				ClosingDate = closingDate,
				SalePrice = salePrice,
				ActionCommission = actionCommission,
				ReferralReceived = referralReceived,
				ReferralPaidOut = referralPaidOut,
				Property = property,
				PaidToCartus = paidToCartus,
				PaidToAgent = paidToAgent,
				CheckMailed = checkMailed,
				ReferralType = referralType,
				IdAgent = idAgent
			});
		}
	}
}
