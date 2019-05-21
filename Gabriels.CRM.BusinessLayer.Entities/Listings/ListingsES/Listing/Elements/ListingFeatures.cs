using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class ListingFeatures : SalesFeaturesBase
    {
        public ListingBaths Baths { get; set; }

        public int Bedrooms { get; set; }

        public string RentalFrequency { get; set; }

        public int Rooms { get; set; }

        public int RemodeledYear { get; set; }

        public string[] LandUsages { get; set; }

        public string[] LifeStyleTypes { get; set; }

        public string[] Options { get; set; }

        public string[] PurchaseTypes { get; set; }
    }
}