using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common
{
	public class CatchAllItem
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("values")]
		public string[] Values { get; set; }
	}
}