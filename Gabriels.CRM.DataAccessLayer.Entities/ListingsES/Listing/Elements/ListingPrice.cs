using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class ListingPrice
    {
        [JsonProperty("display")]
        public string Display { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("local")]
        public string Local { get; set; }

        [JsonProperty("localCurrency")]
        public string LocalCurrency { get; set; }

        [JsonProperty("sqFootAverageValue")]
        public string SqFootAverageValue { get; set; }

		[Nested]
		[JsonProperty("changePercentage")]
        public ChangePercentage ChangePercentage { get; set; }

		[Nested]
		[JsonProperty("history")]
        public History[] History { get; set; }

		[Nested]
		[JsonProperty("maintenance")]
        public Maintenance Maintenance { get; set; }

		[Nested]
		[JsonProperty("tax")]
        public Tax Tax { get; set; }

		[Nested]
		[JsonProperty("rental")]
        public PriceRental Rental { get; set; }
    }
}