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

        [JsonProperty("regions")]
        public Regions Regions { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("streetDisplay")]
        public MultiLanguageField StreetDisplay { get; set; }

        [JsonProperty("crossStreet")]
        public string CrossStreet { get; set; }

        [JsonProperty("neighborhood")]
        public MultiLanguageField Neighborhood { get; set; }

        [JsonProperty("city")]
        public MultiLanguageField City { get; set; }

        [JsonProperty("subdivision")]
        public MultiLanguageField Subdivision { get; set; }

        [JsonProperty("county")]
        public MultiLanguageField County { get; set; }

        [JsonProperty("state")]
        public MultiLanguageField State { get; set; }

        [JsonProperty("stateAbbreviation")]
        public string StateAbbreviation { get; set; }

        [JsonProperty("stateGroup")]
        public MultiLanguageField StateGroup { get; set; }

        [JsonProperty("country")]
        public MultiLanguageField Country { get; set; }

        [JsonProperty("countryISO3")]
        public string CountryISO3 { get; set; }

        [JsonProperty("countryGroup")]
        public MultiLanguageField CountryGroup { get; set; }

        [JsonProperty("full")]
        public MultiLanguageField Full { get; set; }


    }
}
