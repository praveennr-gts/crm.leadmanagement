using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod
{
    public class RentalInfo
    {
        [JsonProperty("availability")]
        public string Availability { get; set; }

		[Nested]
		[JsonProperty("periods")]
        public Period[] Periods { get; set; }
    }
}