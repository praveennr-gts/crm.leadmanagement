using System.Text.Json;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Workflows;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Workflows;

// ── Create workflow ───────────────────────────────────────────────────────

public sealed record CreateWorkflowCommand(string Name, string? Description, bool IsActive, int IdAppUser)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflows:{IdAppUser}"];
}

public sealed class CreateWorkflowCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<CreateWorkflowCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWorkflowCommand cmd, CancellationToken ct)
    {
        var workflow = new Workflow
        {
            Name = cmd.Name,
            Description = cmd.Description,
            Status = cmd.IsActive ? 1 : 0
        };
        var id = await repository.CreateWorkflowAsync(workflow, ct);
        return Result.Success(id);
    }
}

// ── Update workflow ───────────────────────────────────────────────────────

public sealed record UpdateWorkflowCommand(int IdWorkflow, string Name, string? Description, bool IsActive, int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflows:{IdAppUser}", $"workflow:{IdWorkflow}"];
}

public sealed class UpdateWorkflowCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<UpdateWorkflowCommand, Result>
{
    public async Task<Result> Handle(UpdateWorkflowCommand cmd, CancellationToken ct)
    {
        var workflow = new Workflow
        {
            IdDripMarketingWorkflow = cmd.IdWorkflow,
            Name = cmd.Name,
            Description = cmd.Description,
            Status = cmd.IsActive ? 1 : 0
        };
        await repository.UpdateWorkflowAsync(workflow, ct);
        return Result.Success();
    }
}

// ── Remove workflow ───────────────────────────────────────────────────────

public sealed record RemoveWorkflowCommand(int IdWorkflow, int IdAppUser)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflows:{IdAppUser}", $"workflow:{IdWorkflow}"];
}

public sealed class RemoveWorkflowCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<RemoveWorkflowCommand, Result>
{
    public async Task<Result> Handle(RemoveWorkflowCommand cmd, CancellationToken ct)
    {
        await repository.RemoveWorkflowAsync(cmd.IdWorkflow, ct);
        return Result.Success();
    }
}

// ── Create workflow task ──────────────────────────────────────────────────

public sealed record CreateWorkflowTaskCommand(
    int IdWorkflow,
    string TaskType,
    int DelayDays,
    JsonElement? TaskData)
    : IRequest<Result<int>>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflow:{IdWorkflow}:tasks"];
}

public sealed class CreateWorkflowTaskCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<CreateWorkflowTaskCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateWorkflowTaskCommand cmd, CancellationToken ct)
    {
        var task = new WorkflowTask
        {
            IdDripMarketingWorkflow = cmd.IdWorkflow,
            DelayValue = cmd.DelayDays,
            DelayInDays = cmd.DelayDays.ToString(),
            WorkflowTaskDescription = cmd.TaskData.HasValue
                ? cmd.TaskData.Value.GetRawText()
                : null
        };
        var id = await repository.CreateWorkflowTaskAsync(task, ct);
        return Result.Success(id);
    }
}

// ── Update workflow task ──────────────────────────────────────────────────

public sealed record UpdateWorkflowTaskCommand(
    int IdWorkflow,
    int IdTask,
    string TaskType,
    int DelayDays,
    JsonElement? TaskData)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflow:{IdWorkflow}:tasks"];
}

public sealed class UpdateWorkflowTaskCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<UpdateWorkflowTaskCommand, Result>
{
    public async Task<Result> Handle(UpdateWorkflowTaskCommand cmd, CancellationToken ct)
    {
        var task = new WorkflowTask
        {
            IdDripMarketingWorkflowTask = cmd.IdTask,
            IdDripMarketingWorkflow = cmd.IdWorkflow,
            DelayValue = cmd.DelayDays,
            DelayInDays = cmd.DelayDays.ToString(),
            WorkflowTaskDescription = cmd.TaskData.HasValue
                ? cmd.TaskData.Value.GetRawText()
                : null
        };
        await repository.UpdateWorkflowTaskAsync(task, ct);
        return Result.Success();
    }
}

// ── Remove workflow task ──────────────────────────────────────────────────

public sealed record RemoveWorkflowTaskCommand(int IdWorkflow, int IdTask)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflow:{IdWorkflow}:tasks"];
}

public sealed class RemoveWorkflowTaskCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<RemoveWorkflowTaskCommand, Result>
{
    public async Task<Result> Handle(RemoveWorkflowTaskCommand cmd, CancellationToken ct)
    {
        await repository.RemoveWorkflowTaskAsync(cmd.IdWorkflow, cmd.IdTask, ct);
        return Result.Success();
    }
}

// ── Set share option ──────────────────────────────────────────────────────

public sealed record SetWorkflowShareOptionCommand(int IdWorkflow, int ShareOption, int[]? IdTargets)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"workflow:{IdWorkflow}:share"];
}

public sealed class SetWorkflowShareOptionCommandHandler(IWorkflowRepository repository)
    : IRequestHandler<SetWorkflowShareOptionCommand, Result>
{
    public async Task<Result> Handle(SetWorkflowShareOptionCommand cmd, CancellationToken ct)
    {
        await repository.SetWorkflowShareOptionAsync(cmd.IdWorkflow, cmd.ShareOption, cmd.IdTargets, ct);
        return Result.Success();
    }
}
