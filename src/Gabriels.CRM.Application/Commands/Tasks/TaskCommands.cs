using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Tasks;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Tasks;

// ── Save task (create or update) ───────────────────────────────────────────

public sealed record SaveTaskCommand(
    int? IdTask,
    string Title,
    string? Description,
    int? IdContact,
    DateOnly? DueDate,
    int? Priority,
    int? Status,
    int IdAppUser)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags =>
        IdContact.HasValue
            ? [$"tasks:{IdAppUser}", $"tasks:contact:{IdContact}"]
            : [$"tasks:{IdAppUser}"];
}

public sealed class SaveTaskCommandHandler(ITaskRepository repository)
    : IRequestHandler<SaveTaskCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveTaskCommand cmd, CancellationToken ct)
    {
        var task = new CrmTask
        {
            IdTask = cmd.IdTask ?? 0,
            Subject = cmd.Title,
            Notes = cmd.Description,
            IdContact = cmd.IdContact ?? 0,
            dueDate = cmd.DueDate?.ToString("yyyy-MM-dd"),
            IdTaskPriority = cmd.Priority ?? 0,
            IdTaskStatus = cmd.Status ?? 0
        };
        var id = await repository.SaveTaskAsync(task, ct);
        return Result.Success(id);
    }
}
