using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ContactAreaESInfo
	{
		[JsonProperty("name")]
		public string Name { get; set; }

		[JsonProperty("region")]
		public string Region { get; set; }
	}
}