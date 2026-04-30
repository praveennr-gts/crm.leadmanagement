namespace Gabriels.CRM.Domain.Entities.Contacts.SyncApi;

public class ContactBulkSync
{
    public int IdContact { get; set; }
    public string ExternalSyncId { get; set; } = string.Empty;
    public int SyncProviderType { get; set; }
}
