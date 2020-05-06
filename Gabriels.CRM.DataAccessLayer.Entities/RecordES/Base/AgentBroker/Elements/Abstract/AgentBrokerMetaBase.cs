using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract
{
    public abstract class AgentBrokerMetaBase : MetaBase
    {
        [JsonProperty("contact")]
        public AgentBrokerContactBase Contact { get; set; }

        [JsonProperty("foreignKey")]
        public string ForeignKey { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("leads")]
        public AgentBrokerLeads Leads { get; set; }

        [JsonProperty("serviceAreas")]
        public string[] ServiceAreas { get; set; }

        [JsonProperty("listings")]
        public AgentBrokerListingsBase Listings { get; set; }

        [JsonProperty("customSEOPath")]
        public string CustomSEOPath { get; set; }
    }
}