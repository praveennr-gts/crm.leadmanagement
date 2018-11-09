using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Getters
{
	public interface IContactInfoByContactESInfoGetter
	{
		Task<ContactInfo> GetRecordAsync(ContactESInfo contactESInfo);
	}
}