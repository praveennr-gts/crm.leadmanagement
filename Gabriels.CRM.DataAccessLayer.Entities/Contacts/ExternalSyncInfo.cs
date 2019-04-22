namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
	public class ExternalSyncInfo
	{
		public int IdContact { get; set; }

		public string ExternalSyncId { get; set; }

		public int SyncProviderType { get; set; }
	}
}