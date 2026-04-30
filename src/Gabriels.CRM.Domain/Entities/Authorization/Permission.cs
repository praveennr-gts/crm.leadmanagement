namespace Gabriels.CRM.Domain.Entities.Authorization;

public class Permission
{
    public int IdPermission { get; set; }
    public string Key { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}
