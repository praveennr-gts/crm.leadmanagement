using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract
{
    public abstract class SalesAdvertiserBase
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; }

        [JsonProperty("parentCompanyName")]
        public string ParentCompanyName { get; set; }

		[Nested]
		[JsonProperty("homepageUrl")]
        public MultiLanguageField HomepageUrl { get; set; }

        [JsonProperty("calBRENumber")]
        public string CalBreNumber { get; set; }
    }
}