using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	internal interface IContactSortFieldProvider
	{
		SortField GetSortField(string orderBy, bool orderAscending, QueryContainer queryContainer);
	}
}