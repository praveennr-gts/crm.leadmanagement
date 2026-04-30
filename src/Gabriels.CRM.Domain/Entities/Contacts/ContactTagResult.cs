namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactTagResult
{
    public int IdTag { get; set; }
    public bool IsDuplicate { get; set; }
    public string Message { get; set; } = string.Empty;
}
