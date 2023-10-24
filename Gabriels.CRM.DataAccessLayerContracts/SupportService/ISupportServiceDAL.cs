using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.SupportService
{
	public interface ISupportServiceDAL
	{
		Task<IEnumerable<TicketInfo>> GetTicketsAsync(int idAppUser, int start, int count, string type,
			string sortColumn, string sortMode, string searchKey);

		Task<TicketsConfigurationInfo> GetTicketsManagerAsync(int idAppUser);

		Task<IEnumerable<ProductTypeInfo>> GetProductTypesAsync(int idAppUser);

		Task<IEnumerable<TicketTypeInfo>> GetTicketTypesAsync(int idAppUser);

		Task<IEnumerable<TicketStatusTypeInfo>> GetTicketStatusTypesAsync(int idAppUser);

		Task<IEnumerable<TicketCostTypeInfo>> GetTicketCostTypesAsync(int idAppUser);
	}
}
