using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class ListingInfoForChannel : ListingCount
    {
        [JsonProperty("featuredCount")]
        public ulong FeaturedCount { get; set; }

        [JsonProperty("newConstructionCount")]
        public ulong NewConstructionCount { get; set; }

        [JsonProperty("openHousesCount")]
        public ulong OpenHousesCount { get; set; }

        [JsonProperty("priceReducedCount")]
        public ulong PriceReducedCount { get; set; }

        [JsonProperty("price")]
        public PriceRange Price { get; set; }
    }
}