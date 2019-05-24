using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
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

		[Nested]
		[JsonProperty("title")]
        public MultiLanguageField Title { get; set; }

        [JsonProperty("qualifications")]
        public string Qualifications { get; set; }

        [JsonProperty("featured")]
        public bool Featured { get; set; }

        [JsonProperty("photo")]
        public string Photo { get; set; }

		[Nested]
		[JsonProperty("address")]
        public AgentAddress Address { get; set; }

		[Nested]
		[JsonProperty("socialMedia")]
        public SocialMedia SocialMedia { get; set; }

		[Nested]
		[JsonProperty("contact")]
        public SalesAgentContact Contact { get; set; }
    }
}