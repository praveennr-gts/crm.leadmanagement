using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Getters
{
	public interface IContactESInfoByContactInfoGetter
	{
		Task<ContactESInfo> GetRecordAsync(ContactInfo dbContactInfo, ContactInfo contactInfo = null);
	}
}