using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class Schools
    {
        [JsonProperty("district")]
        public District District { get; set; }

        [JsonProperty("elementary")]
        public Parent Elementary { get; set; }

        [JsonProperty("middle")]
        public Parent Middle { get; set; }

        [JsonProperty("high")]
        public Parent High { get; set; }
    }
}