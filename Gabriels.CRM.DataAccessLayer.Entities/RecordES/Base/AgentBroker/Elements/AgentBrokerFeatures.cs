using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements
{
    public class AgentBrokerFeatures
    {
        [JsonProperty("spokenLanguages")]
        public string[] SpokenLanguages { get; set; }
    }
}