using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract
{
    public abstract class AgentBrokerMediaBase : MediaBase
    {
        [JsonProperty("banner")]
        public string Banner { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; }

        [JsonProperty("photo")]
        public string Photo { get; set; }
    }
}