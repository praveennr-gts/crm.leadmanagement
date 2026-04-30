namespace Gabriels.CRM.Domain.Entities.Authorization;

public class View
{
    public int IdView { get; set; }
    public string Name { get; set; } = string.Empty;
    public IEnumerable<Permission> Permissions { get; set; } = [];
    public IEnumerable<string> PermissionKeys { get; set; } = [];
}
