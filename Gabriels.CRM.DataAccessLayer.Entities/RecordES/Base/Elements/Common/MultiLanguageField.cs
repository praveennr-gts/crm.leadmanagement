using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common
{
	public struct MultiLanguageField
	{
		[JsonProperty("eng")]
		public string Value { get; set; }
	}
}