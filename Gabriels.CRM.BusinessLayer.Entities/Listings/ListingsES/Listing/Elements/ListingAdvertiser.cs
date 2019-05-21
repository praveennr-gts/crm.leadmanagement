using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class ListingAdvertiser : SalesAdvertiserBase
    {
        public MultiLanguageField ListingUrl { get; set; }

        public DeepLink DeepLink { get; set; }

        public string ListingAttribution { get; set; }

        public string ListingCourtesyText { get; set; }
    }
}