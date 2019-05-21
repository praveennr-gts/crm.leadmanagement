using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common.Abstract;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract
{
    public abstract class SalesMeta : MetaBase
    {
        public string Type { get; set; }

        public string IdWeb { get; set; }

        public SalesDateBase Date { get; set; }

        public SalesLeads Leads { get; set; }

        public string IdAffiliate { get; set; }

        public string SourceName { get; set; }
    }
}