using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.SupportService
{
	public interface ISupportServiceBL
	{
		Task<IEnumerable<Ticket>> GetTicketsAsync(int idAppUser, int start, int count, string type,
			string sortColumn, string sortMode, string searchKey);

		Task<TicketsConfiguration> GetTicketsConfigurationAsync(int idAppUser);
	}
}
