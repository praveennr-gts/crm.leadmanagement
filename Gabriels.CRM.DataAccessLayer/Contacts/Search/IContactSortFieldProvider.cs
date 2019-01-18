using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	internal interface IContactSortFieldProvider
	{
		SortField GetSortField(string orderBy, bool orderAscending, QueryContainer queryContainer);
	}
}