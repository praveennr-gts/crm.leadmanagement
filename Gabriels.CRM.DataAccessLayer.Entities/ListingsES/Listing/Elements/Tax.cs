using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class Tax
    {
        [JsonProperty("year")]
        public string Year { get; set; }

        [JsonProperty("annual")]
        public Annual Annual { get; set; }

        [JsonProperty("monthly")]
        public Annual Monthly { get; set; }
    }
}