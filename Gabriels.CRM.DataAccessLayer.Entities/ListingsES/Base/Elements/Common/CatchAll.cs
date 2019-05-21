using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common
{
    public class CatchAll
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("items")]
        public CatchAllItem[] Items { get; set; }
    }
}