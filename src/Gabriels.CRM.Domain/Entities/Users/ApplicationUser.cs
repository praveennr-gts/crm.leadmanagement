namespace Gabriels.CRM.Domain.Entities.Users;

/// <summary>
/// Replaces ApplicationUser from the legacy Common.Entities project.
/// Preserved exactly — contains multi-tenant context (Website + Context + Agent).
/// Stored in Redis-backed session (replaces InProc ASP.NET session).
/// </summary>
public sealed class ApplicationUser
{
    public int IdAppUser { get; init; }
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public bool IsActive { get; init; }
    public Context CurrentContext { get; set; } = new();
    public IReadOnlyList<Context> Contexts { get; init; } = [];
    public WebsiteInfo? Website { get; init; }
    public AgentInfo? Agent { get; init; }
    public DateTime LastLoginAt { get; init; }
    public IReadOnlyList<string> Roles { get; init; } = [];
}

public sealed class Context
{
    public int IdContext { get; init; }
    public int IdAppUserContext { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsDefault { get; init; }
    public int WebsiteId { get; init; }
    public string? TimeZoneId { get; init; }
}

public sealed class WebsiteInfo
{
    public int IdWebsite { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Domain { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public sealed class AgentInfo
{
    public int IdAgent { get; init; }
    public int IdAppUser { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public int? IdContext { get; init; }
}
