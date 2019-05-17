using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common.Abstract
{
    public abstract class MetaBase
    {
        [JsonProperty("priority")]
        public string Priority { get; set; }
    }
}