using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements.Abstract;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ListingAdvertiser : SalesAdvertiserBase
	{
		[Nested]
		[JsonProperty("listingUrl")]
		public MultiLanguageField ListingUrl { get; set; }

		[Nested]
		[JsonProperty("deepLink")]
		public DeepLink DeepLink { get; set; }

		[JsonProperty("listingAttribution")]
		public string ListingAttribution { get; set; }

		[JsonProperty("listingCourtesyText")]
		public string ListingCourtesyText { get; set; }
	}
}