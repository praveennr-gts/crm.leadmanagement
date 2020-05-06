using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ListingMedia : SalesMedia
	{
		[JsonProperty("flipBook")]
		public string FlipBook { get; set; }

		[JsonProperty("marketingLogo")]
		public string MarketingLogo { get; set; }
	}
}