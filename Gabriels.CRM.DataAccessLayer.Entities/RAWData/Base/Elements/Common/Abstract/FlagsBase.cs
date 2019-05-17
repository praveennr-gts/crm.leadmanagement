using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common.Abstract
{
    public abstract class FlagsBase
    {
        [JsonProperty("excludeOnPAW")]
        public bool ExcludeOnPAW { get; set; }

        [JsonProperty("featuredCode")]
        public string FeaturedCode { get; set; }
    }
}