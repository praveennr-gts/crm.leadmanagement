namespace Gabriels.CRM.Domain.Entities.Account;

public class BrokerDocument
{
    public int IdDocument { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
}
