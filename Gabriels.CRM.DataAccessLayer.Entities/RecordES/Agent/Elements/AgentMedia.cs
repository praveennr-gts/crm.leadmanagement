using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentMedia : AgentBrokerMediaBase
    {
        [JsonProperty("backgroundImage")]
        public string BackgroundImage { get; set; }

        [JsonProperty("videos")]
        public Video[] Videos { get; set; }
    }
}