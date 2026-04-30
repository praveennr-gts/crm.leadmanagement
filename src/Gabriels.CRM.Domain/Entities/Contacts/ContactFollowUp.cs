namespace Gabriels.CRM.Domain.Entities.Contacts;

public class ContactFollowUp
{
    public int IdContact { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime LastActive { get; set; }
    public string LastActivity { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int DaysNoAction { get; set; }
    public string ContactStatus { get; set; } = string.Empty;
    public IEnumerable<string> Types { get; set; } = [];
}
