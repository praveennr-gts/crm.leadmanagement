using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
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