using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class OpenHouse
    {
        [JsonProperty("from")]
        public DateTimeOffset From { get; set; }

        [JsonProperty("to")]
        public DateTimeOffset To { get; set; }

        [JsonProperty("requiresAppointment", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RequiresAppointment { get; set; }

        [JsonProperty("custom", NullValueHandling = NullValueHandling.Ignore)]
        public string Custom { get; set; }
    }
}