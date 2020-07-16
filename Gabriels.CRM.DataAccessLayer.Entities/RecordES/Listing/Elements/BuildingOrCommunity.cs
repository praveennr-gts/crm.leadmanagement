using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class BuildingOrCommunity
	{
		[JsonProperty("id")]
		public string Id { get; set; }

		[Nested]
		[JsonProperty("name")]
		public MultiLanguageField Name { get; set; }

		[JsonProperty("builderName")]
		public string BuilderName { get; set; }

		[JsonProperty("floors")]
		public string Floors { get; set; }

		[JsonProperty("units")]
		public string Units { get; set; }

		[JsonProperty("unitId")]
		public string UnitId { get; set; }
	}
}