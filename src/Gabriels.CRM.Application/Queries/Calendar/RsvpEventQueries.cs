using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Calendar;

// ── Get RSVP events ────────────────────────────────────────────────────────

public sealed record GetRsvpEventsQuery(int IdAppUser)
    : IRequest<Result<IReadOnlyList<RsvpEvent>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"rsvp-events:{IdAppUser}"];
}

public sealed class GetRsvpEventsQueryHandler(ICalendarRepository repository)
    : IRequestHandler<GetRsvpEventsQuery, Result<IReadOnlyList<RsvpEvent>>>
{
    public async Task<Result<IReadOnlyList<RsvpEvent>>> Handle(GetRsvpEventsQuery query, CancellationToken ct)
    {
        var events = await repository.GetRsvpEventsAsync(query.IdAppUser, ct);
        return Result.Success(events);
    }
}

// ── Get RSVP event by id ───────────────────────────────────────────────────

public sealed record GetRsvpEventByIdQuery(int IdRsvpEvent)
    : IRequest<Result<RsvpEvent?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"rsvp-event:{IdRsvpEvent}"];
}

public sealed class GetRsvpEventByIdQueryHandler(ICalendarRepository repository)
    : IRequestHandler<GetRsvpEventByIdQuery, Result<RsvpEvent?>>
{
    public async Task<Result<RsvpEvent?>> Handle(GetRsvpEventByIdQuery query, CancellationToken ct)
    {
        var ev = await repository.GetRsvpEventByIdAsync(query.IdRsvpEvent, ct);
        return Result.Success(ev);
    }
}

// ── Get RSVP event recipients ──────────────────────────────────────────────

public sealed record GetRsvpEventRecipientsQuery(int IdRsvpEvent)
    : IRequest<Result<IReadOnlyList<RsvpRecipient>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"rsvp-event:{IdRsvpEvent}:recipients"];
}

public sealed class GetRsvpEventRecipientsQueryHandler(ICalendarRepository repository)
    : IRequestHandler<GetRsvpEventRecipientsQuery, Result<IReadOnlyList<RsvpRecipient>>>
{
    public async Task<Result<IReadOnlyList<RsvpRecipient>>> Handle(GetRsvpEventRecipientsQuery query, CancellationToken ct)
    {
        var recipients = await repository.GetRsvpEventRecipientsAsync(query.IdRsvpEvent, ct);
        return Result.Success(recipients);
    }
}
