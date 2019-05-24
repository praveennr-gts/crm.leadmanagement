using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Schools
	{
		[Nested]
		[JsonProperty("district")]
        public District District { get; set; }

		[Nested]
		[JsonProperty("elementary")]
        public Parent Elementary { get; set; }

		[Nested]
		[JsonProperty("middle")]
        public Parent Middle { get; set; }

		[Nested]
		[JsonProperty("high")]
        public Parent High { get; set; }
    }
}