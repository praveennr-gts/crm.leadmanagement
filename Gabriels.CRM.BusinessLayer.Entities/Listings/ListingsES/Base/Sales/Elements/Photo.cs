using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class Photo
    {
        public string Url { get; set; }

        public MultiLanguageField Caption { get; set; }

        public string[] Views { get; set; }
    }
}