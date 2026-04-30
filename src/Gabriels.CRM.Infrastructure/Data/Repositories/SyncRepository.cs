using Dapper;
using Gabriels.CRM.Domain.Entities.Sync;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class SyncRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : ISyncRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    // ── Sync-enabled users ──────────────────────────────────────────────────

    public async Task<IReadOnlyList<SyncAppUser>> GetExchangeSyncUsersAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        // usp_Utility_GetExchangeSyncAppUser — existing SP (ExchangeWebServicesIntegration Node.js).
        // Node.js calls it once per SyncType (10/20/30/40) + SyncProviderType.
        // .NET worker processes all sync types per user in one pass, so we pass SyncType=0 (all users).
        // DB team: make @SyncType and @IsInitSync optional (DEFAULT 0) if not already.
        var rows = await conn.QueryAsync<SyncAppUser>(new CommandDefinition(
            "usp_Utility_GetExchangeSyncAppUser",
            new { IsInitSync = false, SyncType = 0, SyncProviderType = 1 },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<SyncAppUser>> GetGoogleSyncUsersAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        // usp_Utility_RefreshGoogleAccessToken — existing SP (GoogleSync Node.js), returns all Google-sync-enabled users
        var rows = await conn.QueryAsync<SyncAppUser>(new CommandDefinition(
            "usp_Utility_RefreshGoogleAccessToken",
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.ToList().AsReadOnly();
    }

    public async Task UpdateGoogleTokensAsync(int idAppUser, string accessToken, string expirationDate, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        // usp_CRM_UpdateAppUser — existing SP used by Node.js for all AppUser field updates
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateAppUser",
            new { IdAppUser = idAppUser, GoogleSyncAccessToken = accessToken, GoogleSyncExpirationDate = expirationDate },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<SyncAppUser>> GetUsersNeedingGoogleCalendarSetupAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<SyncAppUser>(new CommandDefinition(
            "usp_Utility_CreateGoogleCalendar",
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<SyncAppUser>> GetUsersNeedingGoogleContactGroupSetupAsync(CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<SyncAppUser>(new CommandDefinition(
            "usp_Utility_CreateGoogleContactGroups",
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.ToList().AsReadOnly();
    }

    public async Task UpdateGoogleSyncSetupAsync(int idAppUser, string? googleCalendarId, string? contactGroupResourceName, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateAppUser",
            new { IdAppUser = idAppUser, GoogleSyncIdCalendar = googleCalendarId, GoogleSyncIdContactFolder = contactGroupResourceName },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Calendar ────────────────────────────────────────────────────────────

    public async Task<int> CreateCalendarEventFromSyncAsync(
        int idAppUserContext, int idAccountGroup, int idAccount, string idAgent,
        string title, string? description, bool isPrivate,
        DateTime startDate, DateTime endDate, bool isAllDay,
        string externalSyncId, DateTime dateModified, int syncProviderType,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition(
            "usp_CRM_CreateCalendarEvent",
            new
            {
                IdAppUserContext  = idAppUserContext,
                IdAccountGroup    = idAccountGroup,
                IdAccount         = idAccount,
                IdAgent           = idAgent,
                IdEventType       = 10,   // fixed: EWS/Graph synced event type
                Title             = title,
                Description       = description,
                IsPrivate         = isPrivate ? "Y" : "N",
                StartDate         = startDate,
                EndDate           = endDate,
                IsAllDay          = isAllDay ? "Y" : "N",
                ExternalSyncId    = externalSyncId,
                DateModified      = dateModified,
                SyncProviderType  = syncProviderType
            },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateCalendarEventFromSyncAsync(
        int idCalendarEvent, string externalSyncId, int idEventStatus,
        string title, string? description, bool isPrivate,
        DateTime startDate, DateTime endDate, bool isAllDay,
        DateTime dateModified, int idAppUserContext, int syncProviderType,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCalendarEvent",
            new
            {
                IdCalendarEvent   = idCalendarEvent,
                ExternalSyncId    = externalSyncId,
                IdEventStatus     = idEventStatus,
                Title             = title,
                Description       = description,
                IsPrivate         = isPrivate ? "Y" : "N",
                StartDate         = startDate,
                EndDate           = endDate,
                IsAllDay          = isAllDay ? "Y" : "N",
                DateModified      = dateModified,
                IdAppUserContext  = idAppUserContext,
                SyncProviderType  = syncProviderType
            },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateCalendarExternalSyncIdAsync(int idCalendarEvent, string externalSyncId, string authenticationToken, int syncProviderType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCalendarExternalSyncId",
            new { IdCalendarEvent = idCalendarEvent, ExternalSyncId = externalSyncId, AuthenticationToken = authenticationToken, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<SyncCalendarEvent>> GetCalendarEventsForOutboundSyncAsync(string authToken, int syncProviderType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<SyncCalendarEvent>(new CommandDefinition(
            "usp_Utility_ProcessExchangeCalendarEvent",
            new { AuthenticationToken = authToken, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.ToList().AsReadOnly();
    }

    // ── Contacts ─────────────────────────────────────────────────────────────

    public async Task<int> CreateContactFromSyncAsync(
        int idAppUser, string name, string? email, string? phone,
        string externalSyncId, DateTime dateModified, int syncProviderType,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition(
            "usp_CRM_EWS_CreateContact",
            new { IdAppUser = idAppUser, Name = name, Email = email, Phone = phone, ExternalSyncId = externalSyncId, DateModified = dateModified, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateContactFromSyncAsync(
        int idAppUserContext, int idContact, DateTime dateModified, int syncProviderType,
        string? name, string? email, string? phone,
        CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_EWS_UpdateContact",
            new { IdAppUserContext = idAppUserContext, IdContact = idContact, DateModified = dateModified, SyncProviderType = syncProviderType, Name = name, Email = email, Phone = phone },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteContactFromSyncAsync(int idAppUserContext, int idContact, DateTime dateModified, int syncProviderType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_EWS_DeleteContact",
            new { IdAppUserContext = idAppUserContext, IdContact = idContact, DateModified = dateModified, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateContactExternalSyncIdAsync(string authToken, int idContact, string externalSyncId, int syncProviderType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateContactExternalSyncId",
            new { AuthenticationToken = authToken, IdContact = idContact, ExternalSyncId = externalSyncId, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<SyncContactInfo>> GetDeletedContactsForOutboundSyncAsync(int idAppUserContext, int syncProviderType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var rows = await conn.QueryAsync<SyncContactInfo>(new CommandDefinition(
            "usp_Utility_ProcessExchangeContact_Deleted",
            new { IdAppUserContext = idAppUserContext, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return rows.ToList().AsReadOnly();
    }

    // ── Mail ─────────────────────────────────────────────────────────────────

    public async Task LogMailMessageAsync(int idAppUserContext, string contactEmail, string message, bool emailSent, bool exchangeAutoSyncEnabled, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_Utility_LogECSMessage",
            new { IdAppUserContext = idAppUserContext, ContactEmail = contactEmail, Message = message, EmailSent = emailSent, ExchangeAutoSyncEnabled = exchangeAutoSyncEnabled },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Error tracking ───────────────────────────────────────────────────────

    public async Task LogSyncFailureAsync(int syncType, string authToken, string responseLog, int syncProviderType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_LogExchangeSyncFailed",
            new { SyncType = syncType, AuthenticationToken = authToken, ResponseLog = responseLog, SyncProviderType = syncProviderType },
            commandType: CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
