using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Photo
    {
        [JsonProperty("url")]
        public string Url { get; set; }

		[Nested]
		[JsonProperty("caption")]
        public MultiLanguageField Caption { get; set; }

        [JsonProperty("views")]
        public string[] Views { get; set; }
    }
}