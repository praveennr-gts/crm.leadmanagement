using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ContactsES
{
	public class ExternalSyncESInfo
	{
		[JsonProperty("externalSyncId")]
		public string ExternalSyncId { get; set; }

		[JsonProperty("syncProviderType")]
		public int SyncProviderType { get; set; }
	}
}