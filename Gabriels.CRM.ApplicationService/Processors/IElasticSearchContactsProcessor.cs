using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.ApplicationService.Processors
{
	public interface IElasticSearchContactsProcessor
	{
		Task<IEnumerable<Contact>> ProcessContactsESInfo(IEnumerable<ContactESInfo> list);
	}
}
