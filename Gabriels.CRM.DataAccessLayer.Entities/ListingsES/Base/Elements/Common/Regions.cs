using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common
{
    public class Regions
    {
        [JsonProperty("neighborhood")]
        public string Neighborhood { get; set; }

        [JsonProperty("subdivision")]
        public string Subdivision { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("county")]
        public string County { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("stateGroup")]
        public string StateGroup { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("countryGroup")]
        public string CountryGroup { get; set; }

        public string GetLowestLevel()
        {
            if (Neighborhood != null)
            {
                return Neighborhood;
            }

            if (City != null)
            {
                return City;
            }

            if (County != null)
            {
                return County;
            }

            if (State != null)
            {
                return State;
            }

            if (StateGroup != null)
            {
                return StateGroup;
            }

            if (Country != null)
            {
                return Country;
            }

            if (CountryGroup != null)
            {
                return CountryGroup;
            }

            return null;
        }
    }
}