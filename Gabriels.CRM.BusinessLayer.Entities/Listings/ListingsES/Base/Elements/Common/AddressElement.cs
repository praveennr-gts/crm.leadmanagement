namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common
{
    public class Address
    {
        /// <summary>
        /// Region id using slash format
        /// "16/200/200008/200008009001/2000080000086"
        /// </summary>
        public string Id { get; set; }

        public bool Primary { get; set; }

        public string GeoStatus { get; set; }

        public Regions Regions { get; set; }

        public string Zip { get; set; }

        public string Street { get; set; }

        public MultiLanguageField StreetDisplay { get; set; }

        public string CrossStreet { get; set; }

        public MultiLanguageField Neighborhood { get; set; }

        public MultiLanguageField City { get; set; }

        public MultiLanguageField Subdivision { get; set; }

        public MultiLanguageField County { get; set; }

        public MultiLanguageField State { get; set; }

        public string StateAbbreviation { get; set; }

        public MultiLanguageField StateGroup { get; set; }

        public MultiLanguageField Country { get; set; }

        public string CountryISO3 { get; set; }

        public MultiLanguageField CountryGroup { get; set; }

        public MultiLanguageField Full { get; set; }


    }
}
