using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Getters
{
	public interface IContactESInfoByContactInfoGetter
	{
		Task<ContactESInfo> GetRecordAsync(ContactInfo dbContactInfo, ContactInfo contactInfo = null);

		Task<string> GetMetadataKeyByIdAsync(Type type, int id);

		Task<IEnumerable<string>> GetMetadataKeysByIdsAsync(Type type, IEnumerable<int> ids);
	}
}