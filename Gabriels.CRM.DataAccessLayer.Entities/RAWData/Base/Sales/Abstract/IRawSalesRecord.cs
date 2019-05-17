using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Record.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Sales.Abstract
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