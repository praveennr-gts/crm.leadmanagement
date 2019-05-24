using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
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