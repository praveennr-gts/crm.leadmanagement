using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Abstract;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements.RentalPeriod;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing
{
    public class ListingES : RawSalesRecord, IListingES
    {
        public new ListingAdvertiser Advertiser
        {
            get { return base.Advertiser as ListingAdvertiser; }
            set { base.Advertiser = value; }
        }

        public BuildingOrCommunity BuildingOrCommunity { get; set; }


        public new ListingFeatures Features
        {
            get { return base.Features as ListingFeatures; }
            set { base.Features = value; }
        }

        public ListingFlags Flags { get; set; }


        public new ListingMedia Media
        {
            get { return base.Media as ListingMedia; }
            set { base.Media = value; }
        }

        public new ListingMeta Meta
        {
            get { return base.Meta as ListingMeta; }
            set { base.Meta = value; }
        }

        public OpenHouse[] OpenHouses { get; set; }

        public ListingPrice Price { get; set; }

        public ListingSizes Size { get; set; }

        public RentalInfo Rental { get; set; }
    }
}