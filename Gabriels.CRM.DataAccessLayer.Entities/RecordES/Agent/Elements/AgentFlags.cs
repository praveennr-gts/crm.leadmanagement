using System.Linq;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class AgentFlags : FlagsBase
    {
        [JsonProperty("status")]
        public string[] Status { get; set; }

        [JsonProperty("hasPressArticles")]
        public bool HasPressArticles { get; set; }

        [JsonProperty("hasTestimonialArticles")]
        public bool HasTestimonialArticles { get; set; }

        [JsonProperty("hasVODListings")]
        public bool HasVODListings { get; set; }

        public bool IsFeatured()
        {
            return Status.Contains(StatusFlagKeys.Featured);
        }

        public AgentFlags()
        {
            Status = new string[0];
        }
    }
}