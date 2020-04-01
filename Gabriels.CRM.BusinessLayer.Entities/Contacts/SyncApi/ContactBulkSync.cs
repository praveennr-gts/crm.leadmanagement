namespace Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi
{
	public class ContactBulkSync
	{
		public int IdContact { get; set; }
		public string ExternalSyncId { get; set; }
		public int SyncProviderType { get; set; }
	}
}
