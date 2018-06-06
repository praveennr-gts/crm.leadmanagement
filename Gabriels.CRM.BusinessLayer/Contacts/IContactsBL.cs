using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsBL
	{
		Task<Contact> GetContactAsync(int idContact);
		Task<ContactResult> CreateContactAsync(Contact contact);
		Task UpdateContactAsync(Contact contact);
		Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact);
		Task AddContactNoteAsync(ContactNote contactNote);
		Task UpdateContactNoteAsync(ContactNote contactNote);
		Task DeleteContactNoteAsync(int idContactNote);
		Task<IEnumerable<ContactNote>> GetContactsNotesAsync(int idContact);
	}
}