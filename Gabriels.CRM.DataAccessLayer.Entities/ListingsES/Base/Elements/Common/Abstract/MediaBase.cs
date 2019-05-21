using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common.Abstract
{
    public abstract class MediaBase
    {
        [JsonProperty("videoEmbedCode")]
        public string VideoEmbedCode { get; set; }

        [JsonProperty("videoSource")]
        public string VideoSource { get; set; }        
    }
}