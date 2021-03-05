using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ApplicationService.Models.ContactsApi
{
	public interface IElasticSearchContactsProcessor
	{
		Task<IEnumerable<Contact>> ProcessContactsESInfo(IEnumerable<ContactESInfo> list);
	}
}
