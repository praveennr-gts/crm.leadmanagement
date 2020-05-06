using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract
{
    public abstract class AgentBrokerDescriptionBase
    {
        [JsonProperty("details")]
        public Details Details { get; set; }

        [JsonProperty("calBRENumber")]
        public string CalBreNumber { get; set; }
        
    }
}