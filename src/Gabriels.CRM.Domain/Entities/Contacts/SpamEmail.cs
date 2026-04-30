namespace Gabriels.CRM.Domain.Entities.Contacts;

public class SpamEmail
{
    public string Email { get; set; } = string.Empty;
    public int ContactCount { get; set; }
}
