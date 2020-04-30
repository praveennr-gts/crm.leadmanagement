using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class SizeInfos
	{
		[Nested]
		[JsonProperty("imperial")]
		public SizeInfo Imperial { get; set; }

		[Nested]
		[JsonProperty("metric")]
		public SizeInfo Metric { get; set; }
	}
}