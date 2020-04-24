using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processors
{
	public interface IContactPhoneProcessor
	{
		Task<IEnumerable<ContactPhone>> GetContactPhonesByIdContactAsync(int idContact);

		bool HasContactDuplicatedPhoneNumbers(Contact contact);
	}
}
