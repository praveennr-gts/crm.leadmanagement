using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract
{
    public class SalesLeads
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("cc")]
        public string[] Cc { get; set; }

        [JsonProperty("bcc")]
        public string[] Bcc { get; set; }
    }
}