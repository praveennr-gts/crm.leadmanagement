using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ExternalSyncESInfo
	{
		[JsonProperty("google")]
		public string Google { get; set; }

		[JsonProperty("outlook")]
		public string Outlook { get; set; }
	}
}