using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class AgentAddress
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("regions")]
        public AgentAddressRegions Regions { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("city")]
        public MultiLanguageField City { get; set; }

        [JsonProperty("state")]
        public MultiLanguageField State { get; set; }

        [JsonProperty("country")]
        public MultiLanguageField Country { get; set; }
    }
}