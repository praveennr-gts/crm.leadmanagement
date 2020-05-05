using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ChangePercentage
	{
		[JsonProperty("latest")]
		public decimal Latest { get; set; }

		[JsonProperty("total")]
		public decimal Total { get; set; }
	}
}