using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract
{
    public abstract class SalesAdvertiserBase
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Logo { get; set; }

        public string ParentCompanyName { get; set; }

        public MultiLanguageField HomepageUrl { get; set; }

        public string CalBreNumber { get; set; }
    }
}