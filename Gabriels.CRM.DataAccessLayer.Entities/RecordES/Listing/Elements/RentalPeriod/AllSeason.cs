using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements.RentalPeriod
{
	public class AllSeason
	{
		[Nested]
		[JsonProperty("min")]
		public Annual Min { get; set; }

		[Nested]
		[JsonProperty("max")]
		public Annual Max { get; set; }
	}
}