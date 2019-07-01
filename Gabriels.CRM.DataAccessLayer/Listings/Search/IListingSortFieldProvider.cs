using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	internal interface IListingSortFieldProvider
	{
		SortField GetSortField(string orderBy, bool orderAscending, QueryContainer queryContainer);
	}
}
