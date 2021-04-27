using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.DataAccessLayerContracts.Lead
{
	public interface ILeadDAL
	{
		Task<IEnumerable<CustomerInfo>> GetCustomerInfoAsync(int idLead);

		Task<int> UpdateCustomerInfoAsync(int idLead, string idAgentSales, string idAgentCsm, int idContractTerm, int idWebsite, int implementationCycle, int implementationType,
			int? monthlyAdvanceAgentWebsite = null, int? poweringAffinity = null, int? poweringXcelerate = null, int? implementationAffinity = null,
			int? implementationXcelerate = null, int? customerTier = null, string betaSiteUrl = null, string productionLaunchUrl = null, string estimatedLaunchDate = null);

		Task<IEnumerable<LeadFlagInfo>> GetLeadFlagAsync(int idAccount, int idAccountGroup);

		Task<int> SaveCustomerAccountHealthSurveyAsync(int idLead, string idUser, int ratingOverall,
			string commentsOverall, int ratingAffinity, string commentsAffinity,
			int ratingXcelerate, string commentsXcelerate, int ratingCustomerService, string commentsCustomerService);
	}
}
