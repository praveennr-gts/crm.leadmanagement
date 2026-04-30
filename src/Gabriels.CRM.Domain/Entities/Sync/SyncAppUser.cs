namespace Gabriels.CRM.Domain.Entities.Sync;

/// <summary>
/// Projection from AppUser table — only the fields the sync workers need.
/// Returned by usp_Utility_GetExchangeSyncUsers / usp_Utility_GetGoogleSyncUsers.
/// </summary>
public sealed class SyncAppUser
{
    public int IdAppUser { get; init; }
    public int IdWebsite { get; init; }
    public int IdAppUserContext { get; init; }
    public int IdAccount { get; init; }
    public int IdAccountGroup { get; init; }
    public string IdAgent { get; init; } = string.Empty;
    public string AuthenticationToken { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;

    // Exchange / Office 365
    public bool ExchangeAutoSyncEnabled { get; init; }
    public string? ExchangeSyncIdCalendar { get; init; }
    public string? ExchangeSyncIdContactFolder { get; init; }

    // Google OAuth — access token may be stale; refresh via GoogleSyncRefreshToken
    public string? GoogleSyncRefreshToken { get; init; }
    public string? GoogleSyncAccessToken { get; init; }
    public string? GoogleSyncExpirationDate { get; init; }

    // Google resource IDs — set during initial setup, null means setup not yet run
    // GoogleSyncIdCalendar: Google Calendar ID for the user's dedicated "CRM" calendar
    // GoogleSyncIdContactFolder: People API resource name for the user's "CRM Contacts" group
    public string? GoogleSyncIdCalendar { get; init; }
    public string? GoogleSyncIdContactFolder { get; init; }
}
