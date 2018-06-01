using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public interface IContactsBL
	{
		Task<ContactResult> CreateContactAsync(Contact contact);
		Task<bool> UpdateContactAsync(Contact contact);
	}
}