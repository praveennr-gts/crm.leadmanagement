using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class Area
    {
        public string Id { get; set; }

        public MultiLanguageField Description { get; set; }

        public string Video { get; set; }
    }
}