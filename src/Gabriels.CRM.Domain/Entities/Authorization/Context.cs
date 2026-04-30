namespace Gabriels.CRM.Domain.Entities.Authorization;

public class Context
{
    public int IdAppUserContext { get; set; }
    public int IdAppUser { get; set; }
    public int IdAccount { get; set; }
    public int IdAccountGroup { get; set; }
    public string AccountHierarchy { get; set; } = string.Empty;
    public IEnumerable<ContextAccount> ContextAccounts { get; set; } = [];
    public string? IdAgent { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public IEnumerable<Role> Roles { get; set; } = [];
    public HashSet<string> Permissions { get; set; } = [];
    public string? Dashboard { get; set; }
    public bool IsTeamLeader { get; set; }
    public bool IsDataLinkCompleted { get; set; }
    public bool DoNotResendVerificationEmail { get; set; }
    public bool DoNotShowPrimaryServiceAreaModel { get; set; }
}
