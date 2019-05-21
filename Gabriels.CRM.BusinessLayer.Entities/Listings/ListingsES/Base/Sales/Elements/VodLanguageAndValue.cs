namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public struct VodLanguageAndValue
    {
        public string LanguageIso { get; private set; }
        public string Value { get; private set; }

        public VodLanguageAndValue(string languageIso, string value)
            : this()
        {
            LanguageIso = languageIso;
            Value = value;
        }
    }
}