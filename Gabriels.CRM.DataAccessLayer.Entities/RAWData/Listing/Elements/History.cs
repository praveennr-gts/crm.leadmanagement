using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Listing.Elements
{
    public class History
    {
        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }
}