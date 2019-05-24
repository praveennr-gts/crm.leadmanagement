using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common
{
    public class Details
	{
		[Nested]
		[JsonProperty("excerpt")]
        public MultiLanguageField Excerpt { get; set; }

		[Nested]
		[JsonProperty("full")]
        public MultiLanguageField Full { get; set; }

		[Nested]
		[JsonProperty("alternative")]
        public MultiLanguageField Alternative { get; set; }
    }
}