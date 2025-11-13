using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements.RentalPeriod;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing
{
	[JsonObject(Title = "listings")]
	[Nest.ElasticsearchType(IdProperty = "Id", RelationName = "listings")]
	public class ListingESInfo : RawSalesRecord, IListingESInfo
	{
		[JsonProperty("_id")]
		public string _Id { get; set; }

		[Nested]
		[JsonProperty("advertiser")]
		public new ListingAdvertiser Advertiser
		{
			get { return base.Advertiser as ListingAdvertiser; }
			set { base.Advertiser = value; }
		}

		[Nested]
		[JsonProperty("buildingOrCommunity")]
		public BuildingOrCommunity BuildingOrCommunity { get; set; }

		[Nested]
		[JsonProperty("features")]
		public new ListingFeatures Features
		{
			get { return base.Features as ListingFeatures; }
			set { base.Features = value; }
		}

		[Nested]
		[JsonProperty("flags")]
		public ListingFlags Flags { get; set; }

		[Nested]
		[JsonProperty("media")]
		public new ListingMedia Media
		{
			get { return base.Media as ListingMedia; }
			set { base.Media = value; }
		}

		[Nested]
		[JsonProperty("meta")]
		public new ListingMeta Meta
		{
			get { return base.Meta as ListingMeta; }
			set { base.Meta = value; }
		}

		[Nested]
		[JsonProperty("openHouses")]
		public OpenHouse[] OpenHouses { get; set; }

		[Nested]
		[JsonProperty("price")]
		public ListingPrice Price { get; set; }

		[Nested]
		[JsonProperty("size")]
		public ListingSizes Size { get; set; }

		[Nested]
		[JsonProperty("rental")]
		public RentalInfo Rental { get; set; }

        [JsonProperty("deletionMark")]
        public bool DeletionMark { get; set; }

        [JsonProperty("status")]
        public bool Status { get; set; }


        public ListingESInfo()
		{
			Advertiser = new ListingAdvertiser();
			Media = new ListingMedia();
			Meta = new ListingMeta();
			Features = new ListingFeatures();
			Flags = new ListingFlags();
			Price = new ListingPrice();
		}
	}
}