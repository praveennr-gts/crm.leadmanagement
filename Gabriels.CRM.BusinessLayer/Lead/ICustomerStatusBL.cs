using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public interface ICustomerStatusBL
	{
		Task<IEnumerable<GTSCustomerLaunchStatus>> GetCustomerStatusByIdAsync(int idLead);
		Task<bool> UpdateLaunchStatusAsync(int idLead, int idLaunchStatus, string dateCreated);
		Task<IEnumerable<LatestLeadMessage>> GetLatestLeadMessageAsync(int timeUnit, int recordCount, string orderBy, bool orderAscending, bool dataFromLog);
	}
}
