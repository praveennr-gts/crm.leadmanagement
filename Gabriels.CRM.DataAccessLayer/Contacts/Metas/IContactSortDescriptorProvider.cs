using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	internal interface IContactSortDescriptorProvider
	{
		SortDescriptor<ContactESInfo> GetSortDescriptor(string orderBy, bool orderAscending);
	}
}