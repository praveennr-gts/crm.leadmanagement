using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements.RentalPeriod;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class ListingPrice
    {
        public string Display { get; set; }

        public string Value { get; set; }

        public string Local { get; set; }

        public string LocalCurrency { get; set; }

        public string SqFootAverageValue { get; set; }

        public ChangePercentage ChangePercentage { get; set; }

        public History[] History { get; set; }

        public Maintenance Maintenance { get; set; }

        public Tax Tax { get; set; }

        public PriceRental Rental { get; set; }
    }
}