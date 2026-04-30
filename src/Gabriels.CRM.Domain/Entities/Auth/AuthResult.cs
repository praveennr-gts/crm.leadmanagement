namespace Gabriels.CRM.Domain.Entities.Auth;

public sealed class AuthResult
{
    public int IdAppUser { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string[] Roles { get; init; } = [];
    public int ContextId { get; init; }
    public int WebsiteId { get; init; }
}

public sealed class ResetTokenInfo
{
    public bool IsValid { get; init; }
    public string Email { get; init; } = string.Empty;
}
