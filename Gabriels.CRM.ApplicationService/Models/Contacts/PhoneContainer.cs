using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	[DataContract(Namespace = "", Name = "Phone")]
	public class PhoneContainer
	{
		[DataMember(Name = "Phone", EmitDefaultValue = false)]
		[JsonProperty("phone")]
		public string Phone { get; set; }

		[JsonIgnore]
		public int IdPhoneType { get; set; }

		[DataMember(Name = "Type", EmitDefaultValue = false)]
		[JsonProperty("type")]
		public string Type { get; set; }

		[DataMember(Name = "IsVerified", EmitDefaultValue = false)]
		[JsonProperty("isVerified", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsVerified { get; set; }

		[DataMember(Name = "IsPrimary", EmitDefaultValue = false)]
		[JsonProperty("isPrimary", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsPrimary { get; set; }
	}
}
