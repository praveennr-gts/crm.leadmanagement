using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Vod
    {
        [JsonProperty("voiceGender")]
        public string VoiceGender { get; set; }

		[Nested]
		[JsonProperty("text")]
        public MultiLanguageField Text { get; set; }

		[Nested]
		public List<VodLanguageAndValue> TextsForAllLanguages { get; set; }

        public Vod()
        {
            TextsForAllLanguages = new List<VodLanguageAndValue>();
        }
    }
}