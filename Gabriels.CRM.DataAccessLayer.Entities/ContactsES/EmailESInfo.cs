using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class EmailESInfo
	{
		[JsonProperty("email")]
		public string Email { get; set; }

		[JsonProperty("isVerified", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsVerified { get; set; }

		[JsonProperty("isPrimary", DefaultValueHandling = DefaultValueHandling.Include)]
		public bool IsPrimary { get; set; }
	}
}