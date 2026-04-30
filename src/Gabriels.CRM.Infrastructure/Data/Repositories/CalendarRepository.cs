using Dapper;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class CalendarRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : ICalendarRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    // ── Calendar events ────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CalendarEvent>> GetEventsAsync(
        CalendarEventFilter filter, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<CalendarEvent>(new CommandDefinition(
            "usp_CRM_GetCalendarEvents",
            new
            {
                filter.IdAppUser,
                From = filter.From?.ToString("yyyy-MM-dd"),
                To = filter.To?.ToString("yyyy-MM-dd"),
                filter.IdContact
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<CalendarEvent>> GetScheduledEventsAsync(
        int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<CalendarEvent>(new CommandDefinition(
            "usp_CRM_GetScheduledCalendarEvents",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> AddEventAsync(CalendarEvent calendarEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddCalendarEvent",
            new
            {
                calendarEvent.Title,
                calendarEvent.Description,
                StartDate = calendarEvent.StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate = calendarEvent.EndDate.ToString("yyyy-MM-dd HH:mm:ss"),
                UnixStartDate = (double)new DateTimeOffset(calendarEvent.StartDate, TimeSpan.Zero).ToUnixTimeSeconds(),
                UnixEndDate = (double)new DateTimeOffset(calendarEvent.EndDate, TimeSpan.Zero).ToUnixTimeSeconds(),
                calendarEvent.IdContact,
                calendarEvent.IdAppUser,
                calendarEvent.IdAgent,
                IsPrivate = calendarEvent.IsPrivate ? 'Y' : 'N',
                IsAllDay = calendarEvent.IsAllDay ? 'Y' : 'N'
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateEventAsync(CalendarEvent calendarEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCalendarEvent",
            new
            {
                calendarEvent.IdCalendarEvent,
                calendarEvent.Title,
                calendarEvent.Description,
                StartDate = calendarEvent.StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate = calendarEvent.EndDate.ToString("yyyy-MM-dd HH:mm:ss"),
                UnixStartDate = (double)new DateTimeOffset(calendarEvent.StartDate, TimeSpan.Zero).ToUnixTimeSeconds(),
                UnixEndDate = (double)new DateTimeOffset(calendarEvent.EndDate, TimeSpan.Zero).ToUnixTimeSeconds(),
                calendarEvent.IdContact,
                IsPrivate = calendarEvent.IsPrivate ? 'Y' : 'N',
                IsAllDay = calendarEvent.IsAllDay ? 'Y' : 'N'
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteEventAsync(int idCalendarEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteCalendarEvent",
            new { IdCalendarEvent = idCalendarEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task MarkAsCompletedAsync(int idCalendarEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_MarkCalendarEventCompleted",
            new { IdCalendarEvent = idCalendarEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── Recurring events ───────────────────────────────────────────────────

    public async Task<RecurringEvent?> GetRecurringEventByIdAsync(
        int idRecurringEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<RecurringEvent>(new CommandDefinition(
            "usp_CRM_GetRecurringEventById",
            new { IdRecurringEvent = idRecurringEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<int> AddRecurringEventAsync(RecurringEvent recurringEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddRecurringCalendarEvent",
            new
            {
                recurringEvent.Title,
                recurringEvent.Description,
                StartDate = recurringEvent.StartDate.ToString("yyyy-MM-dd"),
                EndDate = recurringEvent.EndDate.ToString("yyyy-MM-dd"),
                recurringEvent.StartTime,
                recurringEvent.EndTime,
                recurringEvent.RepeatType,
                recurringEvent.RepeatDays,
                IsRepeating = recurringEvent.IsRepeating ? 'Y' : 'N',
                IsPrivate = recurringEvent.IsPrivate ? 'Y' : 'N',
                IsAllDay = recurringEvent.IsAllDay ? 'Y' : 'N',
                recurringEvent.IdLead,
                recurringEvent.IdAgent
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateRecurringEventAsync(RecurringEvent recurringEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateRecurringCalendarEvent",
            new
            {
                recurringEvent.IdRecurringEvent,
                recurringEvent.Title,
                recurringEvent.Description,
                StartDate = recurringEvent.StartDate.ToString("yyyy-MM-dd"),
                EndDate = recurringEvent.EndDate.ToString("yyyy-MM-dd"),
                recurringEvent.StartTime,
                recurringEvent.EndTime,
                recurringEvent.RepeatType,
                recurringEvent.RepeatDays,
                IsRepeating = recurringEvent.IsRepeating ? 'Y' : 'N',
                IsPrivate = recurringEvent.IsPrivate ? 'Y' : 'N',
                IsAllDay = recurringEvent.IsAllDay ? 'Y' : 'N',
                recurringEvent.IdLead
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteRecurringEventAsync(int idRecurringEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteRecurringCalendarEvent",
            new { IdRecurringEvent = idRecurringEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    // ── RSVP events ────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<RsvpEvent>> GetRsvpEventsAsync(
        int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<RsvpEvent>(new CommandDefinition(
            "usp_CRM_GetRsvpEvents",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<RsvpEvent?> GetRsvpEventByIdAsync(int idRsvpEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<RsvpEvent>(new CommandDefinition(
            "usp_CRM_GetRsvpEventById",
            new { IdRSVPEvent = idRsvpEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<RsvpRecipient>> GetRsvpEventRecipientsAsync(
        int idRsvpEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<RsvpRecipient>(new CommandDefinition(
            "usp_CRM_GetRsvpEventRecipients",
            new { IdRSVPEvent = idRsvpEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> CreateRsvpEventAsync(
        RsvpEvent rsvpEvent, int[] idRecipients, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateRsvpEvent",
            new
            {
                rsvpEvent.Name,
                rsvpEvent.Description,
                StartDate = rsvpEvent.StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate = rsvpEvent.EndDate.ToString("yyyy-MM-dd HH:mm:ss"),
                IsAllDay = rsvpEvent.IsAllDay ? 'Y' : 'N',
                rsvpEvent.ParticipantLimit,
                IdRecipients = string.Join(",", idRecipients)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateRsvpEventAsync(
        RsvpEvent rsvpEvent, int[]? idRecipients, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateRsvpEvent",
            new
            {
                rsvpEvent.IdRSVPEvent,
                rsvpEvent.Name,
                rsvpEvent.Description,
                StartDate = rsvpEvent.StartDate.ToString("yyyy-MM-dd HH:mm:ss"),
                EndDate = rsvpEvent.EndDate.ToString("yyyy-MM-dd HH:mm:ss"),
                IsAllDay = rsvpEvent.IsAllDay ? 'Y' : 'N',
                rsvpEvent.ParticipantLimit,
                IdRecipients = idRecipients is null ? null : string.Join(",", idRecipients)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteRsvpEventAsync(int idRsvpEvent, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteRsvpEvent",
            new { IdRSVPEvent = idRsvpEvent },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task AcknowledgeRsvpEventAsync(
        int idRsvpEvent, int idAppUser, bool attending, string? message, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AcknowledgeRsvpEvent",
            new { IdRSVPEvent = idRsvpEvent, IdAppUser = idAppUser, Attending = attending, Message = message },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
