using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class ListingFeatures : SalesFeaturesBase
	{
		[Nested]
		[JsonProperty("baths")]
        public ListingBaths Baths { get; set; }

        [JsonProperty("bedrooms")]
        public int Bedrooms { get; set; }

        [JsonProperty("rentalFrequency")]
        public string RentalFrequency { get; set; }

        [JsonProperty("rooms")]
        public int Rooms { get; set; }

        [JsonProperty("remodeledYear")]
        public int RemodeledYear { get; set; }

        [JsonProperty("landUsages")]
        public string[] LandUsages { get; set; }

        [JsonProperty("lifeStyleTypes")]
        public string[] LifeStyleTypes { get; set; }

        [JsonProperty("options")]
        public string[] Options { get; set; }

        [JsonProperty("purchaseTypes")]
        public string[] PurchaseTypes { get; set; }
    }
}