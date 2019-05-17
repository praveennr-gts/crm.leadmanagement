using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements
{
    public class Vod
    {
        [JsonProperty("voiceGender")]
        public string VoiceGender { get; set; }

        [JsonProperty("text")]
        public MultiLanguageField Text { get; set; }

        public List<VodLanguageAndValue> TextsForAllLanguages { get; set; }

        public Vod()
        {
            TextsForAllLanguages = new List<VodLanguageAndValue>();
        }
    }
}