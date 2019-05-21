using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing
{
    public class ListingESInfo : RawSalesRecord, IListingESInfo
    {
        [JsonProperty("advertiser")]
        public new ListingAdvertiser Advertiser
        {
            get { return base.Advertiser as ListingAdvertiser; }
            set { base.Advertiser = value; }
        }

        [JsonProperty("buildingOrCommunity")]
        public BuildingOrCommunity BuildingOrCommunity { get; set; }


        [JsonProperty("features")]
        public new ListingFeatures Features
        {
            get { return base.Features as ListingFeatures; }
            set { base.Features = value; }
        }

        [JsonProperty("flags")]
        public ListingFlags Flags { get; set; }


        [JsonProperty("media")]
        public new ListingMedia Media
        {
            get { return base.Media as ListingMedia; }
            set { base.Media = value; }
        }

        [JsonProperty("meta")]
        public new ListingMeta Meta
        {
            get { return base.Meta as ListingMeta; }
            set { base.Meta = value; }
        }

        [JsonProperty("openHouses")]
        public OpenHouse[] OpenHouses { get; set; }

        [JsonProperty("price")]
        public ListingPrice Price { get; set; }

        [JsonProperty("size")]
        public ListingSizes Size { get; set; }

        [JsonProperty("rental")]
        public RentalInfo Rental { get; set; }
    }
}