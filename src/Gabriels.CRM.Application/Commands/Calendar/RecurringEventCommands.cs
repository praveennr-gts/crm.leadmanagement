using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Calendar;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Calendar;

// ── Add recurring event ────────────────────────────────────────────────────

public sealed record AddRecurringEventCommand(
    string Title,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string RecurrenceType,
    DateOnly? RecurrenceEndDate,
    string? Description,
    int? IdContact,
    int IdAppUser,
    string? IdAgent)
    : IRequest<Result<int>>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["recurring-events"];
}

public sealed class AddRecurringEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<AddRecurringEventCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddRecurringEventCommand cmd, CancellationToken ct)
    {
        var ev = new RecurringEvent
        {
            Title = cmd.Title,
            Description = cmd.Description ?? string.Empty,
            StartDate = cmd.StartTime.UtcDateTime,
            EndDate = cmd.RecurrenceEndDate.HasValue
                ? cmd.RecurrenceEndDate.Value.ToDateTime(TimeOnly.MinValue)
                : cmd.EndTime.UtcDateTime,
            StartTime = cmd.StartTime.ToString("HH:mm"),
            EndTime = cmd.EndTime.ToString("HH:mm"),
            RepeatType = cmd.RecurrenceType,
            IdLead = cmd.IdContact ?? 0,
            IdAgent = cmd.IdAgent ?? string.Empty,
            IsRepeating = true
        };
        var id = await repository.AddRecurringEventAsync(ev, ct);
        return Result.Success(id);
    }
}

// ── Update recurring event ─────────────────────────────────────────────────

public sealed record UpdateRecurringEventCommand(
    int IdRecurringEvent,
    string Title,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string RecurrenceType,
    DateOnly? RecurrenceEndDate,
    string? Description,
    int? IdContact)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"recurring-event:{IdRecurringEvent}", "recurring-events"];
}

public sealed class UpdateRecurringEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<UpdateRecurringEventCommand, Result>
{
    public async Task<Result> Handle(UpdateRecurringEventCommand cmd, CancellationToken ct)
    {
        var ev = new RecurringEvent
        {
            IdRecurringEvent = cmd.IdRecurringEvent,
            Title = cmd.Title,
            Description = cmd.Description ?? string.Empty,
            StartDate = cmd.StartTime.UtcDateTime,
            EndDate = cmd.RecurrenceEndDate.HasValue
                ? cmd.RecurrenceEndDate.Value.ToDateTime(TimeOnly.MinValue)
                : cmd.EndTime.UtcDateTime,
            StartTime = cmd.StartTime.ToString("HH:mm"),
            EndTime = cmd.EndTime.ToString("HH:mm"),
            RepeatType = cmd.RecurrenceType,
            IdLead = cmd.IdContact ?? 0,
            IsRepeating = true
        };
        await repository.UpdateRecurringEventAsync(ev, ct);
        return Result.Success();
    }
}

// ── Delete recurring event ─────────────────────────────────────────────────

public sealed record DeleteRecurringEventCommand(int IdRecurringEvent)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"recurring-event:{IdRecurringEvent}", "recurring-events"];
}

public sealed class DeleteRecurringEventCommandHandler(ICalendarRepository repository)
    : IRequestHandler<DeleteRecurringEventCommand, Result>
{
    public async Task<Result> Handle(DeleteRecurringEventCommand cmd, CancellationToken ct)
    {
        await repository.DeleteRecurringEventAsync(cmd.IdRecurringEvent, ct);
        return Result.Success();
    }
}
