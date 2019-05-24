using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesBroker
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

		[Nested]
		[JsonProperty("parent")]
        public Parent Parent { get; set; }

		[Nested]
		[JsonProperty("contact")]
        public SalesBrokerContact Contact { get; set; }
    }
}