using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesAgent
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("subdomain")]
        public string Subdomain { get; set; }

        [JsonProperty("title")]
        public MultiLanguageField Title { get; set; }

        [JsonProperty("qualifications")]
        public string Qualifications { get; set; }

        [JsonProperty("featured")]
        public bool Featured { get; set; }

        [JsonProperty("photo")]
        public string Photo { get; set; }

        [JsonProperty("address")]
        public AgentAddress Address { get; set; }

        [JsonProperty("socialMedia")]
        public SocialMedia SocialMedia { get; set; }

        [JsonProperty("contact")]
        public SalesAgentContact Contact { get; set; }
    }
}