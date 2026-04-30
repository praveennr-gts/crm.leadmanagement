using Gabriels.CRM.Domain.Entities.Calendar;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ICalendarRepository
{
    // ── Calendar events ────────────────────────────────────────────────────
    Task<IReadOnlyList<CalendarEvent>> GetEventsAsync(CalendarEventFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<CalendarEvent>> GetScheduledEventsAsync(int idAppUser, CancellationToken ct = default);
    Task<int> AddEventAsync(CalendarEvent calendarEvent, CancellationToken ct = default);
    Task UpdateEventAsync(CalendarEvent calendarEvent, CancellationToken ct = default);
    Task DeleteEventAsync(int idCalendarEvent, CancellationToken ct = default);
    Task MarkAsCompletedAsync(int idCalendarEvent, CancellationToken ct = default);

    // ── Recurring events ───────────────────────────────────────────────────
    Task<RecurringEvent?> GetRecurringEventByIdAsync(int idRecurringEvent, CancellationToken ct = default);
    Task<int> AddRecurringEventAsync(RecurringEvent recurringEvent, CancellationToken ct = default);
    Task UpdateRecurringEventAsync(RecurringEvent recurringEvent, CancellationToken ct = default);
    Task DeleteRecurringEventAsync(int idRecurringEvent, CancellationToken ct = default);

    // ── RSVP events ────────────────────────────────────────────────────────
    Task<IReadOnlyList<RsvpEvent>> GetRsvpEventsAsync(int idAppUser, CancellationToken ct = default);
    Task<RsvpEvent?> GetRsvpEventByIdAsync(int idRsvpEvent, CancellationToken ct = default);
    Task<IReadOnlyList<RsvpRecipient>> GetRsvpEventRecipientsAsync(int idRsvpEvent, CancellationToken ct = default);
    Task<int> CreateRsvpEventAsync(RsvpEvent rsvpEvent, int[] idRecipients, CancellationToken ct = default);
    Task UpdateRsvpEventAsync(RsvpEvent rsvpEvent, int[]? idRecipients, CancellationToken ct = default);
    Task DeleteRsvpEventAsync(int idRsvpEvent, CancellationToken ct = default);
    Task AcknowledgeRsvpEventAsync(int idRsvpEvent, int idAppUser, bool attending, string? message, CancellationToken ct = default);
}

// ── Filter / result models ─────────────────────────────────────────────────

public sealed class CalendarEventFilter
{
    public int? IdAppUser { get; init; }
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public int? IdContact { get; init; }
}

public sealed class RsvpRecipient
{
    public int IdAppUser { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Response { get; init; }
    public bool IsAttending { get; init; }
}
