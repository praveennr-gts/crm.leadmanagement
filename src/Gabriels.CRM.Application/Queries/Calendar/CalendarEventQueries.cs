using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Calendar;

// ── Get calendar events ────────────────────────────────────────────────────

public sealed record GetCalendarEventsQuery(CalendarEventFilter Filter)
    : IRequest<Result<IReadOnlyList<CalendarEvent>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["calendar-events"];
}

public sealed class GetCalendarEventsQueryHandler(ICalendarRepository repository)
    : IRequestHandler<GetCalendarEventsQuery, Result<IReadOnlyList<CalendarEvent>>>
{
    public async Task<Result<IReadOnlyList<CalendarEvent>>> Handle(GetCalendarEventsQuery query, CancellationToken ct)
    {
        var events = await repository.GetEventsAsync(query.Filter, ct);
        return Result.Success(events);
    }
}

// ── Get scheduled calendar events ─────────────────────────────────────────

public sealed record GetScheduledCalendarEventsQuery(int IdAppUser)
    : IRequest<Result<IReadOnlyList<CalendarEvent>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"calendar-scheduled:{IdAppUser}"];
}

public sealed class GetScheduledCalendarEventsQueryHandler(ICalendarRepository repository)
    : IRequestHandler<GetScheduledCalendarEventsQuery, Result<IReadOnlyList<CalendarEvent>>>
{
    public async Task<Result<IReadOnlyList<CalendarEvent>>> Handle(GetScheduledCalendarEventsQuery query, CancellationToken ct)
    {
        var events = await repository.GetScheduledEventsAsync(query.IdAppUser, ct);
        return Result.Success(events);
    }
}
