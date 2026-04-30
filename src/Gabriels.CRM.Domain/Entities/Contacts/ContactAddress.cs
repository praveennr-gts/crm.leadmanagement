namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactAddress
{
    public string Action { get; set; } = string.Empty;
    public int IdContactAddress { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
