using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements
{
    public class ListingFeatures : SalesFeaturesBase
    {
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