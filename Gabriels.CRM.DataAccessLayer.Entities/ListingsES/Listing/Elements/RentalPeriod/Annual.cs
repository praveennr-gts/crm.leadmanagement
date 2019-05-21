using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod
{
    public class Annual
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("local")]
        public string Local { get; set; }
    }
}