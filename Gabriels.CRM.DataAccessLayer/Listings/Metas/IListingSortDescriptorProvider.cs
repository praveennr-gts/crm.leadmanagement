using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	internal interface IListingSortDescriptorProvider
	{
		SortDescriptor<ListingESInfo> GetSortDescriptor(string orderBy, bool orderAscending);
	}
}
