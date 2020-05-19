using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ListingSizes
	{
		[Nested]
		[JsonProperty("lot")]
		public SizeInfos Lot { get; set; }

		[Nested]
		[JsonProperty("interior")]
		public SizeInfos Interior { get; set; }
	}
}