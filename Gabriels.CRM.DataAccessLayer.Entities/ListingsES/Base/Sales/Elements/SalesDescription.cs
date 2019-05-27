using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesDescription
    {
		[Nested]
        [JsonProperty("details")]
        public Details Details { get; set; }

		[Nested]
		[JsonProperty("ownersQuote")]
        public MultiLanguageField OwnersQuote { get; set; }

		[Nested]
		[JsonProperty("area")]
        public Area Area { get; set; }
    }
}