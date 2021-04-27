using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.DataAccessLayerContracts.Lead
{
	public interface ILeadReferralDAL
	{
		Task<IEnumerable<LeadReferralSourcesInfo>> GetLeadReferralSourcesAsync();
		Task<IEnumerable<LeadReferralCategoryInfo>> GetLeadReferralCategoryAsync();
		Task<IEnumerable<LeadReferralStatusInfo>> GetContactReferralStatusAsync();
		Task<IEnumerable<LeadReferralAgentsInfo>> GetLeadReferralAgentsAsync();
		Task<int> DeleteLeadReferralAsync(int idReferral, int idAppUser);
		Task<IEnumerable<LeadReferralInfo>> GetLeadReferralsAsync(int idAppUser, int referralType, DateTime? start = null, DateTime? end = null, string service = null, int recordsFrom = 0,
			int? recordsTo = null, string searchTerm = null, string orderBy = "Date", bool orderAscending = true);
		Task<IEnumerable<LeadReferralInfo>> GetLeadReferralInfoAsync(int userIdAppUser, int idReferral);
		Task<int> AddLeadReferralInfoAsync(string date, string referralSource,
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
