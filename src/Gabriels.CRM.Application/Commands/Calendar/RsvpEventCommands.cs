using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Calendar;

// ── Create RSVP event ──────────────────────────────────────────────────────

public sealed record CreateRsvpEventCommand(
    string Title,
    DateTimeOffset EventDateTime,
    string? Location,
    string? Description,
    int[]? IdRecipients,
    int IdAppUser)
    : IRequest<Result<int>>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["rsvp-events"];
}

public sealed class CreateRsvpEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<CreateRsvpEventCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateRsvpEventCommand cmd, CancellationToken ct)
    {
        var ev = new RsvpEvent
        {
            Name = cmd.Title,
            Description = cmd.Description ?? string.Empty,
            StartDate = cmd.EventDateTime.UtcDateTime,
            EndDate = cmd.EventDateTime.UtcDateTime
        };
        var id = await repository.CreateRsvpEventAsync(ev, cmd.IdRecipients ?? [], ct);
        return Result.Success(id);
    }
}

// ── Update RSVP event ──────────────────────────────────────────────────────

public sealed record UpdateRsvpEventCommand(
    int IdRsvpEvent,
    string Title,
    DateTimeOffset EventDateTime,
    string? Location,
    string? Description,
    int[]? IdRecipients)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"rsvp-event:{IdRsvpEvent}", "rsvp-events"];
}

public sealed class UpdateRsvpEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<UpdateRsvpEventCommand, Result>
{
    public async Task<Result> Handle(UpdateRsvpEventCommand cmd, CancellationToken ct)
    {
        var ev = new RsvpEvent
        {
            IdRSVPEvent = cmd.IdRsvpEvent,
            Name = cmd.Title,
            Description = cmd.Description ?? string.Empty,
            StartDate = cmd.EventDateTime.UtcDateTime,
            EndDate = cmd.EventDateTime.UtcDateTime
        };
        await repository.UpdateRsvpEventAsync(ev, cmd.IdRecipients, ct);
        return Result.Success();
    }
}

// ── Delete RSVP event ──────────────────────────────────────────────────────

public sealed record DeleteRsvpEventCommand(int IdRsvpEvent)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"rsvp-event:{IdRsvpEvent}", "rsvp-events"];
}

public sealed class DeleteRsvpEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<DeleteRsvpEventCommand, Result>
{
    public async Task<Result> Handle(DeleteRsvpEventCommand cmd, CancellationToken ct)
    {
        await repository.DeleteRsvpEventAsync(cmd.IdRsvpEvent, ct);
        return Result.Success();
    }
}

// ── Acknowledge RSVP event ─────────────────────────────────────────────────

public sealed record AcknowledgeRsvpEventCommand(int IdRsvpEvent, int IdAppUser, bool Attending, string? Message)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"rsvp-event:{IdRsvpEvent}"];
}

public sealed class AcknowledgeRsvpEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<AcknowledgeRsvpEventCommand, Result>
{
    public async Task<Result> Handle(AcknowledgeRsvpEventCommand cmd, CancellationToken ct)
    {
        await repository.AcknowledgeRsvpEventAsync(cmd.IdRsvpEvent, cmd.IdAppUser, cmd.Attending, cmd.Message, ct);
        return Result.Success();
    }
}
