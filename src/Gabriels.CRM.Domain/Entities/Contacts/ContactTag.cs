namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactTag
{
    public string Action { get; set; } = string.Empty;
    public int IdTag { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int? IdTagType { get; set; }
    public bool IsPredefined { get; set; }
    public bool IsCompany { get; set; }
    public bool IsCompanySendOnly { get; set; }
    public bool IsRestricted { get; set; }
    public long? NumberOfContacts { get; set; }
    public string? CreatedByName { get; set; }
}
