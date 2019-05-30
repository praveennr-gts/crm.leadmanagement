using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public interface IContactCollectionCompanyInfoProcessor
	{
		Task ProcessAsync(IEnumerable<Contact> contacts);
	}
}