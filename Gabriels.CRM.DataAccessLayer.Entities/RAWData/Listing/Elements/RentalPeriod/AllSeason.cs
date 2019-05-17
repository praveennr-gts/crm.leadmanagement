using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements.RentalPeriod
{
    public class AllSeason
    {
        [JsonProperty("min")]
        public Annual Min { get; set; }

        [JsonProperty("max")]
        public Annual Max { get; set; }
    }
}