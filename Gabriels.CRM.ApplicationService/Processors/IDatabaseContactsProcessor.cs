using Gabriels.CRM.ApplicationService.Models.Contacts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ApplicationService.Processors
{
	public interface IDatabaseContactsProcessor
	{
		Task<IEnumerable<Contact>> MergeDatabaseInfoInExistingContacts(IEnumerable<Contact> contacts);
	}
}
