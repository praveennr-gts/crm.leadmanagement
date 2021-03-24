using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ILeadReferralBL
	{
		Task<IEnumerable<LeadReferralSources>> GetLeadReferralSourcesAsync();
		Task<IEnumerable<LeadReferralCategory>> GetLeadReferralCategoryAsync();
		Task<IEnumerable<LeadReferralStatus>> GetContactReferralStatusAsync();
		Task<IEnumerable<LeadReferralAgents>> GetLeadReferralAgentsAsync();
		Task<IEnumerable<LeadReferral>> GetLeadReferralInfoAsync(int idReferral);
		Task<bool> DeleteLeadReferralAsync(int idReferral);
		Task<FilteredTableSearchResult> GetLeadReferralsAsync(int referralType, DateTime? start = null, DateTime? end = null, string service = null, int recordsFrom = 0,
			int? recordsTo = null, string searchTerm = null, string orderBy = "Date", bool orderAscending = true);
		Task<bool> AddLeadReferralInfoAsync(string date, string referralSource,
			string referringAgent, string receivingBroker,
			string brokerContact, string phoneNo, string clientName, string clientPhoneNo, string service,
			string address, string category, decimal? agentFee,
			string followUp, decimal? referralDueOut, string notes, string status, decimal? contractPrice,
			string closingDate, decimal? salePrice, decimal? actionCommission,
			decimal? referralReceived, decimal? referralPaidOut, string property, decimal? paidToCartus,
			decimal? paidToAgent, string checkMailed, int? referralType,
			string idAgent, int? registered);
	}
}
