using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentBrokerLeads
    {
        [JsonProperty("cc")]
        public string[] Cc { get; set; }

        [JsonProperty("bcc")]
        public string[] Bcc { get; set; }
    }
}