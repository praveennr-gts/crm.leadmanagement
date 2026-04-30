namespace Gabriels.CRM.Domain.Entities.Account;

public class Office
{
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string AccountHierarchy { get; set; } = string.Empty;
}
