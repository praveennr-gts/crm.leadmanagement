namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactChangeLog
{
    public int IdContactChangeLog { get; set; }
    public int IdContact { get; set; }
    public string Action { get; set; } = string.Empty;
    public bool IsProcessed { get; set; }
    public string Source { get; set; } = string.Empty;
    public string DateCreated { get; set; } = string.Empty;
}
