using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements
{
    public class ListingSizes
    {
        [JsonProperty("lot")]
        public SizeInfos Lot { get; set; }

        [JsonProperty("interior")]
        public SizeInfos Interior { get; set; }
    }
}