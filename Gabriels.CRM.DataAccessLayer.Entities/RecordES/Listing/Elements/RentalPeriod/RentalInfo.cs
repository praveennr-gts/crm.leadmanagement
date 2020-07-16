using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements.RentalPeriod
{
	public class RentalInfo
	{
		[JsonProperty("availability")]
		public string Availability { get; set; }

		[Nested]
		[JsonProperty("periods")]
		public Period[] Periods { get; set; }
	}
}