using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent
{
    public class AgentESInfo : RawAgentBrokerBase, IAgentESInfo
    {
		[JsonProperty("_id")]
		public string _Id { get; set; }

		[JsonProperty("features")]
        public new AgentFeatures Features
        {
            get { return base.Features as AgentFeatures; }
            set { base.Features = value; }
        }

        [JsonProperty("advertiser")]
        public AgentAdvertiser Advertiser { get; set; }

        [JsonProperty("broker")]
        public Elements.Broker Broker { get; set; }

        [JsonProperty("team")]
        public Team Team { get; set; }

        [JsonProperty("description")]
        public new AgentDescription Description
        {
            get { return base.Description as AgentDescription; }
            set { base.Description = value; }
        }

        [JsonProperty("flags")]
        public new AgentFlags Flags
        {
            get { return base.Flags as AgentFlags; }
            set { base.Flags = value; }
        }

        [JsonProperty("media")]
        public new AgentMedia Media 
        {
            get { return base.Media as AgentMedia; }
            set { base.Media = value; }
        }

        [JsonProperty("meta")]
        public new AgentMeta Meta
        {
            get { return base.Meta as AgentMeta; }
            set { base.Meta = value; }
        }
    }
}