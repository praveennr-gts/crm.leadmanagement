using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class ListingBaths
    {
        [JsonProperty("full")]
        public int Full { get; set; }

        [JsonProperty("partial")]
        public int Partial { get; set; }
    }
}