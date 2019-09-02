using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
	public interface IListingESByListingESInfoGetter
	{
		ListingES GetListingES(ListingESInfo listingESInfo, bool usePriceLocal = false, int noOfPhotos = 6);
	}
}