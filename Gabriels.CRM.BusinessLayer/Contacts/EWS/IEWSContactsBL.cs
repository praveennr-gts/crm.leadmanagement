using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.EWS
{
	public interface IEWSContactsBL
	{
		Task<bool> ShouldSyncXcelerateToExchange(DateTime? startDateModified, DateTime endDateModidified);
		Task<IEnumerable<Contact>> GetContactsAsync();
		Task DeleteByIdAsync(int idContact);
		Task CreateContactAsync(int idContact);

	}
}