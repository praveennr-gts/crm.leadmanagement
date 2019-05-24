using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Record;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales
{
    public class RawSalesRecord : RawRecord, IRawSalesRecord
    {
		[Nested]
		[JsonProperty("advertiser")]
        public SalesAdvertiserBase Advertiser { get; set; }

		[Nested]
		[JsonProperty("agents")]
        public SalesAgent[] Agents { get; set; }

		[Nested]
		[JsonProperty("backfill")]
        public Backfill Backfill { get; set; }

		[Nested]
		[JsonProperty("broker")]
        public SalesBroker Broker { get; set; }

		[Nested]
		[JsonProperty("description")]
        public SalesDescription Description { get; set; }

		[Nested]
		[JsonProperty("features")]
        public SalesFeaturesBase Features { get; set; }

		[Nested]
		[JsonProperty("media")]
        public new SalesMedia Media
        {
            get { return base.Media as SalesMedia; }
            set { base.Media = value; }
        }

		[Nested]
		[JsonProperty("meta")]
        public new SalesMeta Meta
        {
            get { return base.Meta as SalesMeta; }
            set { base.Meta = value; }
        }

		[Nested]
		[JsonProperty("schools")]
        public Schools Schools { get; set; }
    }
}