using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public interface IContactsBL
	{
		Task<Contact> GetContactAsync(int idContact);
		Task<ContactResult> CreateContactAsync(Contact contact);
		Task UpdateContactAsync(Contact contact);
	}
}