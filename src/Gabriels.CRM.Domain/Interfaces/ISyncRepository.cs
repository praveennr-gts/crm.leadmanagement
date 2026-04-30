using Gabriels.CRM.Domain.Entities.Sync;

namespace Gabriels.CRM.Domain.Interfaces;

/// <summary>
/// All sync-specific stored procedure calls — provider-agnostic where possible via SyncProviderType param.
/// Replaces EWSContactsBL / EWSContactsDAL / AppUserController sync methods.
/// </summary>
public interface ISyncRepository
{
    // ── Sync-enabled users ──────────────────────────────────────────────────
    /// <summary>
    /// usp_Utility_GetExchangeSyncAppUser — users with ExchangeSyncEnabled=1 or ExchangeServerSyncEnabled=1.
    /// Legacy SP name preserved (used by ExchangeWebServicesIntegration Node.js).
    /// </summary>
    Task<IReadOnlyList<SyncAppUser>> GetExchangeSyncUsersAsync(CancellationToken ct = default);

    /// <summary>
    /// usp_Utility_RefreshGoogleAccessToken — returns all users with GoogleSyncEnabled=1 and a refresh token.
    /// Node.js GoogleSync calls this as the first step of every sync cycle to get all sync-enabled users.
    /// </summary>
    Task<IReadOnlyList<SyncAppUser>> GetGoogleSyncUsersAsync(CancellationToken ct = default);

    /// <summary>
    /// usp_CRM_UpdateAppUser — persists refreshed Google access token + expiry back to AppUser row.
    /// Passes GoogleSyncAccessToken and GoogleSyncExpirationDate params (same SP Node.js uses for all AppUser updates).
    /// </summary>
    Task UpdateGoogleTokensAsync(int idAppUser, string accessToken, string expirationDate, CancellationToken ct = default);

    // ── Google initial setup (runs once per new user) ────────────────────────
    /// <summary>
    /// usp_Utility_CreateGoogleCalendar — returns users with GoogleSyncEnabled=1 but no GoogleSyncIdCalendar yet.
    /// After creating the Google calendar, call UpdateGoogleSyncSetupAsync to persist the calendar ID.
    /// </summary>
    Task<IReadOnlyList<SyncAppUser>> GetUsersNeedingGoogleCalendarSetupAsync(CancellationToken ct = default);

    /// <summary>
    /// usp_Utility_CreateGoogleContactGroups — returns users with GoogleSyncEnabled=1 but no GoogleSyncIdContactFolder yet.
    /// </summary>
    Task<IReadOnlyList<SyncAppUser>> GetUsersNeedingGoogleContactGroupSetupAsync(CancellationToken ct = default);

    /// <summary>usp_CRM_UpdateAppUser — saves the Google Calendar ID and/or Contact Group resource name after initial creation.</summary>
    Task UpdateGoogleSyncSetupAsync(int idAppUser, string? googleCalendarId, string? contactGroupResourceName, CancellationToken ct = default);

    // ── Calendar (Exchange→CRM direction) ───────────────────────────────────
    /// <summary>usp_CRM_CreateCalendarEvent — creates a CRM calendar event from an external provider event.</summary>
    Task<int> CreateCalendarEventFromSyncAsync(
        int idAppUserContext, int idAccountGroup, int idAccount, string idAgent,
        string title, string? description, bool isPrivate,
        DateTime startDate, DateTime endDate, bool isAllDay,
        string externalSyncId, DateTime dateModified, int syncProviderType,
        CancellationToken ct = default);

    /// <summary>usp_CRM_UpdateCalendarEvent — updates an existing CRM calendar event from an external change.</summary>
    Task UpdateCalendarEventFromSyncAsync(
        int idCalendarEvent, string externalSyncId, int idEventStatus,
        string title, string? description, bool isPrivate,
        DateTime startDate, DateTime endDate, bool isAllDay,
        DateTime dateModified, int idAppUserContext, int syncProviderType,
        CancellationToken ct = default);

    /// <summary>usp_CRM_UpdateCalendarExternalSyncId — links a CRM event to the ID of the event just created in an external provider.</summary>
    Task UpdateCalendarExternalSyncIdAsync(int idCalendarEvent, string externalSyncId, string authenticationToken, int syncProviderType, CancellationToken ct = default);

    /// <summary>usp_Utility_ProcessExchangeCalendarEvent — CRM events that should be pushed outbound to an external provider.</summary>
    Task<IReadOnlyList<SyncCalendarEvent>> GetCalendarEventsForOutboundSyncAsync(string authToken, int syncProviderType, CancellationToken ct = default);

    // ── Contacts (bidirectional) ─────────────────────────────────────────────
    /// <summary>usp_CRM_EWS_CreateContact — creates a CRM contact from an external provider contact.</summary>
    Task<int> CreateContactFromSyncAsync(
        int idAppUser, string name, string? email, string? phone,
        string externalSyncId, DateTime dateModified, int syncProviderType,
        CancellationToken ct = default);

    /// <summary>usp_CRM_EWS_UpdateContact — updates a CRM contact from an external change.</summary>
    Task UpdateContactFromSyncAsync(
        int idAppUserContext, int idContact, DateTime dateModified, int syncProviderType,
        string? name, string? email, string? phone,
        CancellationToken ct = default);

    /// <summary>usp_CRM_EWS_DeleteContact — marks a CRM contact as deleted when removed from external provider.</summary>
    Task DeleteContactFromSyncAsync(int idAppUserContext, int idContact, DateTime dateModified, int syncProviderType, CancellationToken ct = default);

    /// <summary>usp_CRM_UpdateContactExternalSyncId — links a CRM contact to the external provider ID after outbound push.</summary>
    Task UpdateContactExternalSyncIdAsync(string authToken, int idContact, string externalSyncId, int syncProviderType, CancellationToken ct = default);

    /// <summary>usp_Utility_ProcessExchangeContact_Deleted — CRM contacts marked deleted that should be removed from the external provider.</summary>
    Task<IReadOnlyList<SyncContactInfo>> GetDeletedContactsForOutboundSyncAsync(int idAppUserContext, int syncProviderType, CancellationToken ct = default);

    // ── Mail as activity ────────────────────────────────────────────────────
    /// <summary>
    /// usp_Utility_LogECSMessage — logs an email message as a contact activity.
    /// Message format: &lt;h6&gt;{subject}&lt;/h6&gt;{body}
    /// emailSent=true for SentItems, false for Inbox.
    /// </summary>
    Task LogMailMessageAsync(int idAppUserContext, string contactEmail, string message, bool emailSent, bool exchangeAutoSyncEnabled, CancellationToken ct = default);

    // ── Error tracking ──────────────────────────────────────────────────────
    /// <summary>usp_CRM_LogExchangeSyncFailed — records a sync failure per user/type/provider for diagnostics.</summary>
    Task LogSyncFailureAsync(int syncType, string authToken, string responseLog, int syncProviderType, CancellationToken ct = default);
}
