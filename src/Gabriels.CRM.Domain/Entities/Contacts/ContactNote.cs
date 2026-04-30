namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactNote
{
    public int IdContactNote { get; set; }
    public int IdContact { get; set; }
    public string Note { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Action { get; set; } = string.Empty;
}
