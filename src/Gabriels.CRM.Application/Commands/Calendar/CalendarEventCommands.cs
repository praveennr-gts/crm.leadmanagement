using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Calendar;

// ── Add calendar event ─────────────────────────────────────────────────────

public sealed record AddCalendarEventCommand(
    string Title,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string? Description,
    string? Location,
    int? IdContact,
    int IdAppUser,
    string? IdAgent)
    : IRequest<Result<int>>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["calendar-events"];
}

public sealed class AddCalendarEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<AddCalendarEventCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddCalendarEventCommand cmd, CancellationToken ct)
    {
        var ev = new CalendarEvent
        {
            Title = cmd.Title,
            Description = cmd.Description ?? string.Empty,
            StartDate = cmd.StartTime.UtcDateTime,
            EndDate = cmd.EndTime.UtcDateTime,
            IdContact = cmd.IdContact ?? 0,
            IdAppUser = cmd.IdAppUser,
            IdAgent = cmd.IdAgent ?? string.Empty
        };
        var id = await repository.AddEventAsync(ev, ct);
        return Result.Success(id);
    }
}

// ── Update calendar event ──────────────────────────────────────────────────

public sealed record UpdateCalendarEventCommand(
    int IdCalendarEvent,
    string Title,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string? Description,
    string? Location,
    int? IdContact)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"calendar-event:{IdCalendarEvent}", "calendar-events"];
}

public sealed class UpdateCalendarEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<UpdateCalendarEventCommand, Result>
{
    public async Task<Result> Handle(UpdateCalendarEventCommand cmd, CancellationToken ct)
    {
        var ev = new CalendarEvent
        {
            IdCalendarEvent = cmd.IdCalendarEvent,
            Title = cmd.Title,
            Description = cmd.Description ?? string.Empty,
            StartDate = cmd.StartTime.UtcDateTime,
            EndDate = cmd.EndTime.UtcDateTime,
            IdContact = cmd.IdContact ?? 0
        };
        await repository.UpdateEventAsync(ev, ct);
        return Result.Success();
    }
}

// ── Delete calendar event ──────────────────────────────────────────────────

public sealed record DeleteCalendarEventCommand(int IdCalendarEvent)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"calendar-event:{IdCalendarEvent}", "calendar-events"];
}

public sealed class DeleteCalendarEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<DeleteCalendarEventCommand, Result>
{
    public async Task<Result> Handle(DeleteCalendarEventCommand cmd, CancellationToken ct)
    {
        await repository.DeleteEventAsync(cmd.IdCalendarEvent, ct);
        return Result.Success();
    }
}

// ── Mark as completed ──────────────────────────────────────────────────────

public sealed record MarkCalendarEventCompletedCommand(int IdCalendarEvent)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"calendar-event:{IdCalendarEvent}", "calendar-events"];
}

public sealed class MarkCalendarEventCompletedCommandHandler(ICalendarRepository repository)
    : IRequestHandler<MarkCalendarEventCompletedCommand, Result>
{
    public async Task<Result> Handle(MarkCalendarEventCompletedCommand cmd, CancellationToken ct)
    {
        await repository.MarkAsCompletedAsync(cmd.IdCalendarEvent, ct);
        return Result.Success();
    }
}
