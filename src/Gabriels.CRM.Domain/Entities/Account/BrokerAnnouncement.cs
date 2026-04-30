namespace Gabriels.CRM.Domain.Entities.Account;

public class BrokerAnnouncement
{
    public int IdAnnouncement { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateOnly? ExpiresOn { get; set; }
    public DateTime DateCreated { get; set; }
    public string? CreatedBy { get; set; }
}
