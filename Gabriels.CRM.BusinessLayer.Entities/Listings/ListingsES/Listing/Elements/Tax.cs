using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements.RentalPeriod;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class Tax
    {
        public string Year { get; set; }

        public Annual Annual { get; set; }

        public Annual Monthly { get; set; }
    }
}