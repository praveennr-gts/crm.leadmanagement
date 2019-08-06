using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
	public interface IListingESByListingESInfoGetter
	{

		ListingES GetListingES(ListingESInfo listingESInfo, bool usePriceLocal = false, int noOfPhotos = 6);
	}
}
