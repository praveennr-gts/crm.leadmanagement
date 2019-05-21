using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class DeepLink
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }
    }
}