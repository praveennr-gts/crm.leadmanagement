namespace Gabriels.CRM.Domain.Entities.Account;

public class MlsBoard
{
    public int IdMls { get; set; }
    public string MlsName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsApproved { get; set; }
}
