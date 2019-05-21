using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Record;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales
{
    public class RawSalesRecord : RawRecord, IRawSalesRecord
    {
        [JsonProperty("advertiser")]
        public SalesAdvertiserBase Advertiser { get; set; }

        [JsonProperty("agents")]
        public SalesAgent[] Agents { get; set; }

        [JsonProperty("backfill")]
        public Backfill Backfill { get; set; }

        [JsonProperty("broker")]
        public SalesBroker Broker { get; set; }
		
        [JsonProperty("description")]
        public SalesDescription Description { get; set; }

        [JsonProperty("features")]
        public SalesFeaturesBase Features { get; set; }

        [JsonProperty("media")]
        public new SalesMedia Media
        {
            get { return base.Media as SalesMedia; }
            set { base.Media = value; }
        }

        [JsonProperty("meta")]
        public new SalesMeta Meta
        {
            get { return base.Meta as SalesMeta; }
            set { base.Meta = value; }
        }

        [JsonProperty("schools")]
        public Schools Schools { get; set; }
    }
}