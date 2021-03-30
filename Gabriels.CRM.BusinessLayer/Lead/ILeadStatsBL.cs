using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ILeadStatsBL
	{
		Task<IEnumerable<LeadStatsCount>> GetContactStatusCountAsync();
		Task<IEnumerable<LatestLeadCount>> GetLatestLeadCountAsync(int mode, int idContactStatus = 0, string idAgentPassed = null);
		Task<IEnumerable<LeadType>> GetLeadTypeAsync(int idAccountGroup, int idAccount, string websiteName = null);
		Task<IEnumerable<ActivitySummary>> GetAgentActivitySummaryAsync(int timeUnit, string idTeam, int idContactStatus);
		Task<IEnumerable<LaunchStatus>> GetCustomerAllStatusAsync();
		Task<IEnumerable<CustomerDocumentTypes>> GetCustomerDocumentTypesAsync();
		Task<bool> UpdateContactStatusAsync(int idContact, int idContactStatus, string reason,
			string competitor, string comments);
	}
}
