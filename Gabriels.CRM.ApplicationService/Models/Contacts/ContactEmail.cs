using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace Gabriels.CRM.ApplicationService.Models.Contacts
{
	/// <summary>
	/// Contact's emails used to synchronize with DE Intranet => Contacts API
	/// </summary>
	[DataContract(Namespace = "", Name = "Email")]
	public class ContactEmail
	{
		[DataMember(Name = "Email", EmitDefaultValue = false)]
		[JsonProperty("email")]
		public string Email { get; set; }

		[DataMember(Name = "IsVerified", EmitDefaultValue = false)]
		[JsonProperty("isVerified", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsVerified { get; set; }

		[DataMember(Name = "IsPrimary", EmitDefaultValue = false)]
		[JsonProperty("isPrimary", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsPrimary { get; set; }
	}
}
