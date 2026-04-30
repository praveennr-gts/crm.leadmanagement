namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactType
{
    public string Action { get; set; } = string.Empty;
    public int IdContactType { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LeadType { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
}
