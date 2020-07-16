using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class Broker
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("parent")]
        public Parent Parent { get; set; }
    }
}