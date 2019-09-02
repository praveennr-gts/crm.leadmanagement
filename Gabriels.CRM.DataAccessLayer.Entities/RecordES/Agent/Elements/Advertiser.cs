using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentAdvertiser
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; }

        [JsonProperty("homepageUrl")]
        public MultiLanguageField HomepageUrl { get; set; }

        [JsonProperty("agentUrl")]
        public MultiLanguageField AgentUrl { get; set; }

        [JsonProperty("deepLink")]
        public DeepLink DeepLink { get; set; }
    }
}