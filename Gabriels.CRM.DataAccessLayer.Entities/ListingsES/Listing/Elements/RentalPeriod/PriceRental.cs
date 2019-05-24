using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod
{
    public class PriceRental
    {
        [JsonProperty("min")]
        public string Min { get; set; }

        [JsonProperty("max")]
        public string Max { get; set; }

		[Nested]
		[JsonProperty("daily")]
        public AllSeason Daily { get; set; }

		[Nested]
		[JsonProperty("weekly")]
        public AllSeason Weekly { get; set; }

		[Nested]
		[JsonProperty("monthly")]
        public AllSeason Monthly { get; set; }

		[Nested]
		[JsonProperty("allSeason")]
        public AllSeason AllSeason { get; set; }
    }
}