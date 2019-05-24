using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesBrokerContact
    {
        [JsonProperty("email")]
        public string Email { get; set; }

		[Nested]
		[JsonProperty("phones")]
        public Phone[] Phones { get; set; }
    }
}