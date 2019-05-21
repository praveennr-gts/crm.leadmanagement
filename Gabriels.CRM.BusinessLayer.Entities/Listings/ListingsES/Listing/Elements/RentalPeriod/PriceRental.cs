namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements.RentalPeriod
{
    public class PriceRental
    {
        public string Min { get; set; }

        public string Max { get; set; }

        public AllSeason Daily { get; set; }

        public AllSeason Weekly { get; set; }

        public AllSeason Monthly { get; set; }

        public AllSeason AllSeason { get; set; }
    }
}