using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesDescription
    {
        [JsonProperty("details")]
        public Details Details { get; set; }

        [JsonProperty("ownersQuote")]
        public MultiLanguageField OwnersQuote { get; set; }

        [JsonProperty("area")]
        public Area Area { get; set; }
    }
}