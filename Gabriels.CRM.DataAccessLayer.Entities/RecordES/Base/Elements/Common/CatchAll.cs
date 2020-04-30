using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common
{
	public class CatchAll
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[Nested]
		[JsonProperty("items")]
		public CatchAllItem[] Items { get; set; }
	}
}