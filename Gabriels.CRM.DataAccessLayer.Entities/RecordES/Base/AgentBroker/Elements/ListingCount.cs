using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements
{
    public class ListingCount
    {
        [JsonProperty("count")]
        public long Count { get; set; }
    }
}