using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Workflows;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Workflows;

// ── Get workflows ─────────────────────────────────────────────────────────

public sealed record GetWorkflowsQuery(int IdAppUser)
    : IRequest<Result<IReadOnlyList<Workflow>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"workflows:{IdAppUser}"];
}

public sealed class GetWorkflowsQueryHandler(IWorkflowRepository repository)
    : IRequestHandler<GetWorkflowsQuery, Result<IReadOnlyList<Workflow>>>
{
    public async Task<Result<IReadOnlyList<Workflow>>> Handle(GetWorkflowsQuery query, CancellationToken ct)
    {
        var workflows = await repository.GetWorkflowsAsync(query.IdAppUser, ct);
        return Result.Success(workflows);
    }
}

// ── Get workflow by id ────────────────────────────────────────────────────

public sealed record GetWorkflowByIdQuery(int IdWorkflow)
    : IRequest<Result<Workflow?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"workflow:{IdWorkflow}"];
}

public sealed class GetWorkflowByIdQueryHandler(IWorkflowRepository repository)
    : IRequestHandler<GetWorkflowByIdQuery, Result<Workflow?>>
{
    public async Task<Result<Workflow?>> Handle(GetWorkflowByIdQuery query, CancellationToken ct)
    {
        var workflow = await repository.GetWorkflowByIdAsync(query.IdWorkflow, ct);
        return Result.Success(workflow);
    }
}

// ── Get workflow tasks ────────────────────────────────────────────────────

public sealed record GetWorkflowTasksQuery(int IdWorkflow)
    : IRequest<Result<IReadOnlyList<WorkflowTask>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"workflow:{IdWorkflow}:tasks"];
}

public sealed class GetWorkflowTasksQueryHandler(IWorkflowRepository repository)
    : IRequestHandler<GetWorkflowTasksQuery, Result<IReadOnlyList<WorkflowTask>>>
{
    public async Task<Result<IReadOnlyList<WorkflowTask>>> Handle(GetWorkflowTasksQuery query, CancellationToken ct)
    {
        var tasks = await repository.GetWorkflowTasksAsync(query.IdWorkflow, ct);
        return Result.Success(tasks);
    }
}

// ── Get share option ──────────────────────────────────────────────────────

public sealed record GetWorkflowShareOptionQuery(int IdWorkflow)
    : IRequest<Result<WorkflowShareOption?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"workflow:{IdWorkflow}:share"];
}

public sealed class GetWorkflowShareOptionQueryHandler(IWorkflowRepository repository)
    : IRequestHandler<GetWorkflowShareOptionQuery, Result<WorkflowShareOption?>>
{
    public async Task<Result<WorkflowShareOption?>> Handle(GetWorkflowShareOptionQuery query, CancellationToken ct)
    {
        var option = await repository.GetWorkflowShareOptionAsync(query.IdWorkflow, ct);
        return Result.Success(option);
    }
}
