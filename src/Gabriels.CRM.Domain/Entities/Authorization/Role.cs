namespace Gabriels.CRM.Domain.Entities.Authorization;

public class Role
{
    public int IdRole { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public IEnumerable<Permission> Permissions { get; set; } = [];
}
