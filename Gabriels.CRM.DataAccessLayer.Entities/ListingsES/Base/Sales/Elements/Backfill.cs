using Newtonsoft.Json;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Backfill
    {
        [JsonProperty("wLevel10")]
        public string WLevel10 { get; set; }

        [JsonProperty("wLevel20")]
        public string WLevel20 { get; set; }

        [JsonProperty("wLevel30")]
        public string WLevel30 { get; set; }

        [JsonProperty("wLevel40")]
        public string WLevel40 { get; set; }

        [JsonProperty("wLevel50")]
        public string WLevel50 { get; set; }
    }
}