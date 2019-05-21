using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class District
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("seo")]
        public string Seo { get; set; }

        [JsonProperty("parentRegionId")]
        public string ParentRegionId { get; set; }
    }
}