using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	public interface IContactSortDescriptorProvider
	{
		SortDescriptor<ContactESInfo> GetSortDescriptor(string orderBy, bool orderAscending);
	}
}