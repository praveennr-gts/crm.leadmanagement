using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.DataAccessLayerContracts.Lead
{
	public interface ILeadStatsDAL
	{
		Task<IEnumerable<LeadStatsCountInfo>> GetContactStatusCountAsync(int idAppUserContext);
		Task<IEnumerable<LatestLeadCountInfo>> GetLatestLeadCountAsync(int idAppUserContext, int timeUnit,
			int idContactStatus = 0, string idAgentPassed = null);
		Task<IEnumerable<LeadTypeInfo>> GetLeadTypeAsync(int idAccountGroup, int idAccount);
		Task<IEnumerable<ActivitySummaryInfo>> GetAgentActivitySummaryAsync(int timeUnit, string idTeam,
			int idContactStatus, string idAgent, int idAccountGroup, int idAccount);
		Task<IEnumerable<LaunchStatusInfo>> GetCustomerAllStatusAsync();
		Task<IEnumerable<GTSCustomerLaunchStatusInfo>> GetCustomerStatusByIdAsync(int idLead);
		Task<int> UpdateLaunchStatusAsync(int idLead, int idLaunchStatus, DateTime? dateCreated);
		Task<IEnumerable<LatestLeadMessageInfo>> GetLatestLeadMessageAsync(int idAppUserContext, int recordCount = 10);
		Task<IEnumerable<CustomerDocumentTypesInfo>> GetCustomerDocumentTypesAsync();
		Task<int> UpdateContactStatusAsync(int idContact, int idContactStatus, int idAppUserContext, string reason,
			string competitor, string comments);
	}
}
