using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Processsors
{
	public interface IContactCollectionCityRealtyClearingCenterConsultantProcessor
	{
		Task ProcessAsync(IEnumerable<Contact> contacts);

		Task ProcessAsync(IEnumerable<Contact> contacts, IEnumerable<ContactAssignment> contactAssignments);
	}
}
