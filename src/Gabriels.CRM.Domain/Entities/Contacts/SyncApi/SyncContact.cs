namespace Gabriels.CRM.Domain.Entities.Contacts.SyncApi;

public class SyncContact
{
    public int Id { get; set; }
    public int SyncedContactId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? PrimaryPhone { get; set; }
    public string? MobilePhone { get; set; }
    public string? WorkPhone { get; set; }
    public string? Email { get; set; }
    public string? AgentEmail { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Notes { get; set; }
}
