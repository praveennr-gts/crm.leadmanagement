using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.SupportService
{
	public interface ISupportServiceBL
	{
		Task<TicketsConfiguration> GetTicketsConfigurationAsync(int idAppUser);

		Task<bool> SetTicketsConfigurationAsync(TicketsConfiguration ticketConfiguration);

		Task<IEnumerable<Ticket>> GetTicketsAsync(int idAppUser, int start, int count, string type, 
			string sortColumn, string sortMode, string searchKey);

		Task<object> GetTicketAsync(int idAppUser, int idTicket);

		Task<object> SearchTicket(int idAppUser, string searchKey);

		Task<bool> CreateTicket(int idAppUser, string idProduct, string idType, string title, string comment, string attachName, string attachUrl);
	}
}