using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ApplicationService.Models.ContactsApi
{
	interface IElasticSearchContactsProcessor
	{
		Task<IEnumerable<Contact>> ProcessContactsESInfo(IEnumerable<ContactESInfo> list);
	}
}
