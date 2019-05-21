using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Record;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Abstract;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales
{
    public class RawSalesRecord : RawRecord, IRawSalesRecord
    {
        public SalesAdvertiserBase Advertiser { get; set; }

        public SalesAgent[] Agents { get; set; }

        public Backfill Backfill { get; set; }

        public SalesBroker Broker { get; set; }
		
        public SalesDescription Description { get; set; }

        public SalesFeaturesBase Features { get; set; }

        public new SalesMedia Media
        {
            get { return base.Media as SalesMedia; }
            set { base.Media = value; }
        }

        public new SalesMeta Meta
        {
            get { return base.Meta as SalesMeta; }
            set { base.Meta = value; }
        }

        public Schools Schools { get; set; }
    }
}