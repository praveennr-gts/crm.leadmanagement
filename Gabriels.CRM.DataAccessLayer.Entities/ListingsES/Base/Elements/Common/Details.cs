using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common
{
    public class Details
    {
        [JsonProperty("excerpt")]
        public MultiLanguageField Excerpt { get; set; }

        [JsonProperty("full")]
        public MultiLanguageField Full { get; set; }

        [JsonProperty("alternative")]
        public MultiLanguageField Alternative { get; set; }
    }
}