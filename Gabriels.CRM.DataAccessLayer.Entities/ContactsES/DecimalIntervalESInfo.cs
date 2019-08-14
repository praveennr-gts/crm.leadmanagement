using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class DecimalIntervalESInfo
	{
		[JsonProperty("min", DefaultValueHandling = DefaultValueHandling.Include)]
		public decimal? Min { get; set; }

		[JsonProperty("max", DefaultValueHandling = DefaultValueHandling.Include)]
		public decimal? Max { get; set; }
	}
}