using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class ListingMeta : SalesMeta
    {
        public string Website { get; set; }

        public string MarketStatus { get; set; }

        public new ListingDate Date
        {
            get { return base.Date as ListingDate; }
            set { base.Date = value; }
        }

        public string IdDevelopment { get; set; }

        public string IdListHubKey { get; set; }

        public string IdMLS { get; set; }

        public string IdProperty { get; set; }

        public string DataSourceType { get; set; }

        public ListingMeta()
        {
            Date = new ListingDate();
        }
    }
}