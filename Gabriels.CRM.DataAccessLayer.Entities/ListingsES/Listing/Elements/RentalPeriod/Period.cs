using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod
{
    public class Period
    {
        [JsonProperty("seo")]
        public string Seo { get; set; }

		[Nested]
		[JsonProperty("price")]
        public PeriodPrice Price { get; set; }
    }
}