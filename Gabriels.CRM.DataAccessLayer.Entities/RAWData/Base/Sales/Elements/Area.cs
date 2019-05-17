using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements
{
    public class Area
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("description")]
        public MultiLanguageField Description { get; set; }

        [JsonProperty("video")]
        public string Video { get; set; }
    }
}