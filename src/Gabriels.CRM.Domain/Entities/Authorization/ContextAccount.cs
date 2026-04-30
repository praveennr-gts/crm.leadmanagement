namespace Gabriels.CRM.Domain.Entities.Authorization;

public class ContextAccount
{
    public int IdAppUserContext { get; set; }
    public int IdAccountGroup { get; set; }
    public int IdAccount { get; set; }
    public string AccountHierarchy { get; set; } = string.Empty;
}
