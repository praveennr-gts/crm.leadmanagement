using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class SalesDescription
    {
        public Details Details { get; set; }

        public MultiLanguageField OwnersQuote { get; set; }

        public Area Area { get; set; }
    }
}