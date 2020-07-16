using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Record;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker
{
    public abstract class RawAgentBrokerBase : RawRecord, IRawAgentBrokerRecord
    {
        [JsonProperty("description")]
        public AgentBrokerDescriptionBase Description { get; set; }
        
        [JsonProperty("features")]
        public AgentBrokerFeatures Features { get; set; }

        [JsonProperty("flags")]
        public FlagsBase Flags { get; set; }

        [JsonProperty("media")]
        public new AgentBrokerMediaBase Media
        {
            get { return base.Media as AgentBrokerMediaBase; }
            set { base.Media = value; }
        }

        [JsonProperty("meta")]
        public new AgentBrokerMetaBase Meta
        {
            get { return base.Meta as AgentBrokerMetaBase; }
            set { base.Meta = value; }
        }
    }
}