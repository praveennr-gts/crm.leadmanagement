using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class PhoneESInfo
	{
		[JsonProperty("phone")]
		public string Phone { get; set; }

		[JsonIgnore]
		public int IdPhoneType { get; set; }

		[JsonProperty("type")]
		public string Type { get; set; }

		[JsonProperty("isVerified")]
		public bool IsVerified { get; set; }

		[JsonProperty("isPrimary", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsPrimary { get; set; }
	}
}