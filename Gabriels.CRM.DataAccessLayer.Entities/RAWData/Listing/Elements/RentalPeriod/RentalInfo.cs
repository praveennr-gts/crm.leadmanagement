using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements.RentalPeriod
{
    public class RentalInfo
    {
        [JsonProperty("availability")]
        public string Availability { get; set; }

        [JsonProperty("periods")]
        public Period[] Periods { get; set; }
    }
}