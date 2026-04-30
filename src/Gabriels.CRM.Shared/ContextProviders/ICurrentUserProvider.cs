namespace Gabriels.CRM.Shared.ContextProviders;

/// <summary>
/// Replaces IApplicationUserProvider from the legacy project.
/// Resolves the authenticated user from HTTP context claims.
/// </summary>
public interface ICurrentUserProvider
{
    int UserId { get; }
    string Username { get; }
    string Email { get; }
    int WebsiteId { get; }
    int ContextId { get; }
    bool IsAuthenticated { get; }
    IReadOnlyList<string> Roles { get; }
}
