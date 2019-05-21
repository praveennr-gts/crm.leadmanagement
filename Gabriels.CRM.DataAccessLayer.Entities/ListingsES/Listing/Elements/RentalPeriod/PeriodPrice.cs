using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod
{
    public class PeriodPrice
    {
        [JsonProperty("daily")]
        public string Daily { get; set; }

        [JsonProperty("weekly")]
        public string Weekly { get; set; }

        [JsonProperty("monthly")]
        public string Monthly { get; set; }

        [JsonProperty("allSeason")]
        public string AllSeason { get; set; }
    }
}