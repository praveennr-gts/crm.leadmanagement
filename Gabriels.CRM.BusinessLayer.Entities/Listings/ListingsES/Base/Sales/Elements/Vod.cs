using System.Collections.Generic;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class Vod
    {
        public string VoiceGender { get; set; }

        public MultiLanguageField Text { get; set; }

        public List<VodLanguageAndValue> TextsForAllLanguages { get; set; }

        public Vod()
        {
            TextsForAllLanguages = new List<VodLanguageAndValue>();
        }
    }
}