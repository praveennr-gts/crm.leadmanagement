using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ListingBaths
	{
		[JsonProperty("full")]
		public int Full { get; set; }

		[JsonProperty("partial")]
		public int Partial { get; set; }

		[JsonProperty("half")]
		public int Half { get; set; }
	}
}