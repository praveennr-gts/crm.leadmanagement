using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class SizeInfos
    {
        [JsonProperty("imperial")]
        public SizeInfo Imperial { get; set; }

        [JsonProperty("metric")]
        public SizeInfo Metric { get; set; }
    }
}