using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;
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

        [JsonProperty("changePercentage")]
        public ChangePercentage ChangePercentage { get; set; }

        [JsonProperty("history")]
        public History[] History { get; set; }

        [JsonProperty("maintenance")]
        public Maintenance Maintenance { get; set; }

        [JsonProperty("tax")]
        public Tax Tax { get; set; }

        [JsonProperty("rental")]
        public PriceRental Rental { get; set; }
    }
}