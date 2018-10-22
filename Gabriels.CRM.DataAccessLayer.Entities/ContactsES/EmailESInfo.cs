using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class EmailESInfo
	{
		[JsonProperty("email")]
		public string EmailAddress { get; set; }

		[JsonProperty("isVerified")]
		public bool IsVerified { get; set; }

		[JsonProperty("isPrimary", NullValueHandling = NullValueHandling.Ignore)]
		public bool IsPrimary { get; set; }
	}
}