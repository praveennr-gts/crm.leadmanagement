using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common.Abstract;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements.Abstract
{
    public abstract class SalesMeta : MetaBase
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("idWeb")]
        public string IdWeb { get; set; }

		[Nested]
		[JsonProperty("date")]
        public SalesDateBase Date { get; set; }

		[Nested]
		[JsonProperty("leads")]
        public SalesLeads Leads { get; set; }

        [JsonProperty("idAffiliate")]
        public string IdAffiliate { get; set; }

        [JsonProperty("sourceName")]
        public string SourceName { get; set; }
    }
}