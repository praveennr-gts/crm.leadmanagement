using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class DecimalIntervalESInfo
	{
		[JsonProperty("min")]
		public decimal? Min { get; set; }

		[JsonProperty("max")]
		public decimal? Max { get; set; }
	}
}