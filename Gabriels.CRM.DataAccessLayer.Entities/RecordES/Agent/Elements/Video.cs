using System;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent.Elements
{
    public class Video
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("poster")]
        public string Poster { get; set; }

        [JsonProperty("impressions")]
        public string Impressions { get; set; }

        [JsonProperty("dateAdded")]
        public DateTime DateAdded { get; set; }

        [JsonProperty("description")]
        public MultiLanguageField Description { get; set; }
    }
}