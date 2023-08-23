using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Serialization;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ListingMeta : SalesMeta
	{
		[JsonProperty("website")]
		public string Website { get; set; }

		// TODO: DAL. ES. Since sold/rented is in same index as sales/rented, do we need to add a MarketStatus filter to the queries? GTSRENO-42362
		// Available
		// Sold
		// Contract Pending
		// Rented
		// Under Contract
		// Back on Market
		[JsonProperty("marketStatus")]
		public string MarketStatus { get; set; }

		[JsonProperty("date")]
		public new ListingDate Date
		{
			get { return base.Date as ListingDate; }
			set { base.Date = value; }
		}

		[JsonProperty("idDevelopment")]
		public string IdDevelopment { get; set; }

		[JsonProperty("idListHubKey")]
		public string IdListHubKey { get; set; }

		[JsonProperty("idMLS")]
        [JsonConverter(typeof(StringToArrayConverter))]
        public string[] IdMLS { get; set; }

		[JsonProperty("idAgentsShared")]
		public string[] IdAgentsShared { get; set; }

		[JsonProperty("idProperty")]
		public string IdProperty { get; set; }

		[JsonProperty("dataSourceType")]
		public string DataSourceType { get; set; }

		public ListingMeta()
		{
			Date = new ListingDate();
		}
	}
}