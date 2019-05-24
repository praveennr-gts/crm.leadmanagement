using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Area
    {
        [JsonProperty("id")]
        public string Id { get; set; }

		[Nested]
		[JsonProperty("description")]
        public MultiLanguageField Description { get; set; }

        [JsonProperty("video")]
        public string Video { get; set; }
    }
}