using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract
{
	public abstract class MetaBase
	{
		[JsonProperty("priority")]
		public string Priority { get; set; }

		[JsonProperty("mlsOfficeId")]
		public string MlsOfficeId { get; set; }
	}
}