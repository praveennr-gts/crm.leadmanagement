using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesAgentContact
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("fax")]
        public string Fax { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

		[Nested]
		[JsonProperty("phones")]
        public Phone[] Phones { get; set; }
    }
}