using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common
{
    /// <summary>
    /// Container class for a multi language field.
    /// Contains the primary value and a fallback.
    /// ToString() returns either the primary or fallback.
    /// </summary>
    /// <remarks>
    /// ElasticSearch custom deserializer: MultiLanguageFieldConverter
    /// </remarks>
    public struct MultiLanguageField
    {
        private readonly string _value;
        private readonly string _iso;

        public string Value
        {
            get { return _value; }
        }

        public string Iso
        {
            get { return _iso; }
        }

        public MultiLanguageField(string value)
        {
            _value = value;
            _iso = null;
        }

        public MultiLanguageField(Dictionary<string, string> valuesByIso, string languageIso)
            : this()
        {
            _value = GetByIso(valuesByIso, languageIso);
            _iso = languageIso;
            
            var fallbackIso = "eng";
            if(string.IsNullOrEmpty(_value) && !languageIso.Equals(fallbackIso, StringComparison.InvariantCultureIgnoreCase))
            {
                _value = GetByIso(valuesByIso, fallbackIso);
                _iso = fallbackIso;
            }
        }

        private string GetByIso(Dictionary<string, string> valuesByIso, string languageIso)
        {
            string value;
            if (valuesByIso.TryGetValue(languageIso, out value))
            {
                return value;
            }

            return null;
        }

    }
}