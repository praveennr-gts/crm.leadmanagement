using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
    public interface IPocketListingByPocketListingInfoGetter
    {
        PocketListing GetPocketListing(PocketListingInfo pocketListingInfo);
    }
}
