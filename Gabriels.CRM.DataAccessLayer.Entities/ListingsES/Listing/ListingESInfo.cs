using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing
{
	[JsonObject(Title = "listings")]
	[Nest.ElasticsearchType(IdProperty = "Id", Name = "listings")]
	public class ListingESInfo :  IListingESInfo
    {
		//[Nested]
		//[JsonProperty("advertiser")]
  //      public new ListingAdvertiser Advertiser
  //      {
  //          get { return base.Advertiser as ListingAdvertiser; }
  //          set { base.Advertiser = value; }
  //      }

		//[Nested]
		//[JsonProperty("buildingOrCommunity")]
  //      public BuildingOrCommunity BuildingOrCommunity { get; set; }

		//[Nested]
		//[JsonProperty("features")]
  //      public new ListingFeatures Features
  //      {
  //          get { return base.Features as ListingFeatures; }
  //          set { base.Features = value; }
  //      }

		//[Nested]
		//[JsonProperty("flags")]
  //      public ListingFlags Flags { get; set; }

		//[Nested]
		//[JsonProperty("media")]
  //      public new ListingMedia Media
  //      {
  //          get { return base.Media as ListingMedia; }
  //          set { base.Media = value; }
  //      }

		//[Nested]
		//[JsonProperty("meta")]
  //      public new ListingMeta Meta
  //      {
  //          get { return base.Meta as ListingMeta; }
  //          set { base.Meta = value; }
  //      }

		//[Nested]
		//[JsonProperty("openHouses")]
  //      public OpenHouse[] OpenHouses { get; set; }

		//[Nested]
		//[JsonProperty("price")]
  //      public ListingPrice Price { get; set; }

		[Nested]
		[JsonProperty("size")]
        public ListingSizes Size { get; set; }

		[Nested]
		[JsonProperty("rental")]
        public RentalInfo Rental { get; set; }
    }
}