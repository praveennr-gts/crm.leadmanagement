using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements
{
    public class ListingMedia : SalesMedia
    {
        [JsonProperty("flipBook")]
        public string FlipBook { get; set; }

        [JsonProperty("marketingLogo")]
        public string MarketingLogo { get; set; }
    }
}