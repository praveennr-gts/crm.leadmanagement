using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ILeadBL
	{
		Task<IEnumerable<Customer>> GetCustomerInfoAsync(int idLead);

		Task<bool> UpdateCustomerInfoAsync(int idLead, string idAgentSales, string idAgentCsm, int idContractTerm,
			int idWebsite, int implementationCycle, int implementationType, int? monthlyAdvanceAgentWebsite = null, int? poweringAffinity = null, int? poweringXcelerate = null,
			int? implementationAffinity = null, int? implementationXcelerate = null, int? customerTier = null, string betaSiteUrl = null,
			string productionLaunchUrl = null, string estimatedLaunchDate = null);

		Task<IEnumerable<LeadsFlag>> GetLeadFlagAsync(int idAccount, int idAccountGroup);

		Task<bool> SaveCustomerAccountHealthSurveyAsync(int idLead, int ratingOverall,
			string commentsOverall, int ratingAffinity, string commentsAffinity,
			int ratingXcelerate, string commentsXcelerate, int ratingCustomerService, string commentsCustomerService);
	}
}
