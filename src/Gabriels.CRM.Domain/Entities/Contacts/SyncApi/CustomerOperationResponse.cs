namespace Gabriels.CRM.Domain.Entities.Contacts.SyncApi;

public class CustomerOperationResponse
{
    public int? Id { get; set; }
    public int? SyncedContactId { get; set; }
    public bool Successful { get; set; }
    public string? Message { get; set; }
}
