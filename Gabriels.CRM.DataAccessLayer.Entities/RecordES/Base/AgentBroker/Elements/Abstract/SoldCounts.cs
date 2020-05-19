using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract
{
    public class SoldCounts
    {
        [JsonProperty("count")]
        public ulong Count { get; set; }

        [JsonProperty("buyer")]
        public ulong Buyer { get; set; }

        [JsonProperty("seller")]
        public ulong Seller { get; set; }
    }
}