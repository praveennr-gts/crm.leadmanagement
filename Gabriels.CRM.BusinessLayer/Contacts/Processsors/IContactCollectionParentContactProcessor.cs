using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public interface IContactCollectionParentContactProcessor
	{
		Task ProcessAsync(IEnumerable<Contact> contacts);
	}
}
