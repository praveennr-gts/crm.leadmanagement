using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
	public interface IListingESByListingESInfoGetter
	{
		Task<ListingES> GetListingES(ListingESInfo listingESInfo, bool usePriceLocal = false, int noOfPhotos = 6);
	}
}
