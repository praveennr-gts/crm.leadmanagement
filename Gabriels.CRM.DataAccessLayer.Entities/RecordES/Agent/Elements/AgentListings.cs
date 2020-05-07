using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentListings : AgentBrokerListingsBase
    {
        [JsonProperty("rentals")]
        public ListingInfoForChannel Rentals { get; set; }

        [JsonProperty("sales")]
        public ListingInfoForChannel Sales { get; set; }

        [JsonProperty("sold")]
        public SoldCounts Sold { get; set; }

    }
}