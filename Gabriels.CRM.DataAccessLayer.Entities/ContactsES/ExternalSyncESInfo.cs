using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ExternalSyncESInfo
	{
		[JsonProperty("google")]
		public string Google { get; set; }

		[JsonProperty("exchangeOffice365")]
		public string ExchangeOffice365 { get; set; }

		[JsonProperty("exchangeServer")]
		public string ExchangeServer { get; set; }

		[JsonProperty("reSource")]
		public string ReSource { get; set; }
	}
}