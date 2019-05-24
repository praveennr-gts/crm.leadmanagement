using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements.RentalPeriod;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing.Elements
{
    public class Maintenance
	{
		[Nested]
		[JsonProperty("annual")]
        public Annual Annual { get; set; }

		[Nested]
		[JsonProperty("monthly")]
        public Annual Monthly { get; set; }
    }
}