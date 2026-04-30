namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactResult
{
    public int IdContact { get; set; }
    public bool IsDuplicate { get; set; }
    public string Message { get; set; } = string.Empty;
}
