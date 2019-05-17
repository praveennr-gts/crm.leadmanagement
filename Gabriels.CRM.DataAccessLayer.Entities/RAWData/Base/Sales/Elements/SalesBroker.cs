using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements
{
    public class SalesBroker
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("parent")]
        public Parent Parent { get; set; }

        [JsonProperty("contact")]
        public SalesBrokerContact Contact { get; set; }
    }
}