using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentFeatures : AgentBrokerFeatures
    {
        [JsonProperty("designations")]
        public string[] Designations { get; set; }

        [JsonProperty("catchAll")]
        public CatchAll[] CatchAll { get; set; }
    }
}