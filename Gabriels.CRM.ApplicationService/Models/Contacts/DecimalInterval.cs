using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "DecimalInterval")]
	public class DecimalInterval
	{
		[DataMember(Name = "Min", EmitDefaultValue = false)]
		[JsonProperty("min", DefaultValueHandling = DefaultValueHandling.Include)]
		public decimal? Min { get; set; }

		[DataMember(Name = "Max", EmitDefaultValue = false)]
		[JsonProperty("max", DefaultValueHandling = DefaultValueHandling.Include)]
		public decimal? Max { get; set; }
	}
}
