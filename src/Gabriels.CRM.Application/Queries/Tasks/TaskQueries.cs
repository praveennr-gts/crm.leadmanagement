using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Tasks;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Tasks;

// ── Get all tasks ─────────────────────────────────────────────────────────

public sealed record GetAllTasksQuery(TaskFilter Filter)
    : IRequest<Result<IReadOnlyList<CrmTask>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"tasks:{Filter.IdAppUser}"];
}

public sealed class GetAllTasksQueryHandler(ITaskRepository repository)
    : IRequestHandler<GetAllTasksQuery, Result<IReadOnlyList<CrmTask>>>
{
    public async Task<Result<IReadOnlyList<CrmTask>>> Handle(GetAllTasksQuery query, CancellationToken ct)
    {
        var tasks = await repository.GetTasksAsync(query.Filter, ct);
        return Result.Success(tasks);
    }
}

// ── Get task by id ────────────────────────────────────────────────────────

public sealed record GetTaskByIdQuery(int IdTask)
    : IRequest<Result<CrmTask?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"task:{IdTask}"];
}

public sealed class GetTaskByIdQueryHandler(ITaskRepository repository)
    : IRequestHandler<GetTaskByIdQuery, Result<CrmTask?>>
{
    public async Task<Result<CrmTask?>> Handle(GetTaskByIdQuery query, CancellationToken ct)
    {
        var task = await repository.GetTaskByIdAsync(query.IdTask, ct);
        return Result.Success(task);
    }
}

// ── Get task options (statuses + priorities) ──────────────────────────────

public sealed class TaskOptionsDto
{
    public IReadOnlyList<Gabriels.CRM.Domain.Entities.Tasks.TaskStatus> Statuses { get; init; } = [];
    public IReadOnlyList<TaskPriority> Priorities { get; init; } = [];
}

public sealed record GetTaskOptionsQuery : IRequest<Result<TaskOptionsDto>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["task-options"];
}

public sealed class GetTaskOptionsQueryHandler(ITaskRepository repository)
    : IRequestHandler<GetTaskOptionsQuery, Result<TaskOptionsDto>>
{
    public async Task<Result<TaskOptionsDto>> Handle(GetTaskOptionsQuery query, CancellationToken ct)
    {
        var statuses = await repository.GetTaskStatusesAsync(ct);
        var priorities = await repository.GetTaskPrioritiesAsync(ct);
        return Result.Success(new TaskOptionsDto { Statuses = statuses, Priorities = priorities });
    }
}
