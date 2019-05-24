using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common
{
    public class Address
    {
        /// <summary>
        /// Region id using slash format
        /// "16/200/200008/200008009001/2000080000086"
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("primary")]
        public bool Primary { get; set; }

        [JsonProperty("geoStatus")]
        public string GeoStatus { get; set; }

		[Nested]
		[JsonProperty("regions")]
        public Regions Regions { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

		[Nested]
		[JsonProperty("streetDisplay")]
        public MultiLanguageField StreetDisplay { get; set; }

        [JsonProperty("crossStreet")]
        public string CrossStreet { get; set; }

		[Nested]
		[JsonProperty("neighborhood")]
        public MultiLanguageField Neighborhood { get; set; }

		[Nested]
		[JsonProperty("city")]
        public MultiLanguageField City { get; set; }

		[Nested]
		[JsonProperty("subdivision")]
        public MultiLanguageField Subdivision { get; set; }

		[Nested]
		[JsonProperty("county")]
        public MultiLanguageField County { get; set; }

		[Nested]
		[JsonProperty("state")]
        public MultiLanguageField State { get; set; }

        [JsonProperty("stateAbbreviation")]
        public string StateAbbreviation { get; set; }

		[Nested]
		[JsonProperty("stateGroup")]
        public MultiLanguageField StateGroup { get; set; }

		[Nested]
		[JsonProperty("country")]
        public MultiLanguageField Country { get; set; }

        [JsonProperty("countryISO3")]
        public string CountryISO3 { get; set; }

		[Nested]
		[JsonProperty("countryGroup")]
        public MultiLanguageField CountryGroup { get; set; }

		[Nested]
		[JsonProperty("full")]
        public MultiLanguageField Full { get; set; }


    }
}
