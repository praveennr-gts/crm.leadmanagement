using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Record.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Abstract
{
    public interface IRawSalesRecord : IRawRecord
    {
        SalesAdvertiserBase Advertiser { get; }
        SalesAgent[] Agents { get; }
        Backfill Backfill { get; }
        SalesBroker Broker { get; }
        SalesDescription Description { get; }
        SalesFeaturesBase Features { get; }
        new SalesMedia Media { get; }
        new SalesMeta Meta { get; }
        Schools Schools { get; }
    }
}