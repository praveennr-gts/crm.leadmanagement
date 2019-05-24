using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class AgentAddress
    {
        [JsonProperty("id")]
        public string Id { get; set; }

		[Nested]
		[JsonProperty("regions")]
        public AgentAddressRegions Regions { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

		[Nested]
		[JsonProperty("city")]
        public MultiLanguageField City { get; set; }

		[Nested]
		[JsonProperty("state")]
        public MultiLanguageField State { get; set; }

		[Nested]
		[JsonProperty("country")]
        public MultiLanguageField Country { get; set; }
    }
}