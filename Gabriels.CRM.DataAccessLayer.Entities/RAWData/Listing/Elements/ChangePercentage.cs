using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements
{
    public class ChangePercentage
    {
        [JsonProperty("latest")]
        public decimal Latest { get; set; }

        [JsonProperty("total")]
        public decimal Total { get; set; }
    }
}