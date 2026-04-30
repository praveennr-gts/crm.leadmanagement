namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactStatus
{
    public int IdContactStatus { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int NumberOfContacts { get; set; }
}
