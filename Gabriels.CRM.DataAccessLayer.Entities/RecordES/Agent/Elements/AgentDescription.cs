using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.AgentBroker.Elements.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentDescription : AgentBrokerDescriptionBase
    {
        [JsonProperty("agentType")]
        public string AgentType { get; set; }

        [JsonProperty("recognition")]
        public string Recognition { get; set; }

        [JsonProperty("qualifications")]
        public string Qualifications { get; set; }

        [JsonProperty("tagLine")]
        public string TagLine { get; set; }

        [JsonProperty("title")]
        public string[] Title { get; set; }

        [JsonProperty("headline")]
        public MultiLanguageField Headline { get; set; }

        [JsonProperty("hobbies")]
        public MultiLanguageField Hobbies { get; set; }

        [JsonProperty("otherAwardsRecognition")]
        public MultiLanguageField OtherAwardsRecognition { get; set; }

        [JsonProperty("specializations")]
        public MultiLanguageField Specializations { get; set; }

        [JsonProperty("transactions")]
        public MultiLanguageField Transactions { get; set; }

        [JsonProperty("license")]
        public string License { get; set; }
    }
}