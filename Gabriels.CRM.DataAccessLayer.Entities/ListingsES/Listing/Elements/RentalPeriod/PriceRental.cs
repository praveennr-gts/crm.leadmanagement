using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod
{
    public class PriceRental
    {
        [JsonProperty("min")]
        public string Min { get; set; }

        [JsonProperty("max")]
        public string Max { get; set; }

        [JsonProperty("daily")]
        public AllSeason Daily { get; set; }

        [JsonProperty("weekly")]
        public AllSeason Weekly { get; set; }

        [JsonProperty("monthly")]
        public AllSeason Monthly { get; set; }

        [JsonProperty("allSeason")]
        public AllSeason AllSeason { get; set; }
    }
}