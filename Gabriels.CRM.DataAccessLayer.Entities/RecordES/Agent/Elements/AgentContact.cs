using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentContact : AgentBrokerContactBase
    {
        [JsonProperty("externalUrl")]
        public string ExternalUrl { get; set; }

        [JsonProperty("subdomain")]
        public string Subdomain { get; set; }

        [JsonProperty("agentWebsiteUrl")]
        public string AgentWebsiteUrl { get; set; }
    }
}