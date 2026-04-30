using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Leads;

// ── Get lead routing ───────────────────────────────────────────────────────

public sealed record GetLeadRoutingQuery(int IdLead)
    : IRequest<Result<LeadRouting?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}:routing"];
}

public sealed class GetLeadRoutingQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadRoutingQuery, Result<LeadRouting?>>
{
    public async Task<Result<LeadRouting?>> Handle(GetLeadRoutingQuery query, CancellationToken ct)
    {
        var routing = await repository.GetRoutingAsync(query.IdLead, ct);
        return Result.Success(routing);
    }
}

// ── Get agents on duty ─────────────────────────────────────────────────────

public sealed record GetAgentsOnDutyQuery
    : IRequest<Result<IReadOnlyList<AgentRank>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["agents-on-duty"];
}

public sealed class GetAgentsOnDutyQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetAgentsOnDutyQuery, Result<IReadOnlyList<AgentRank>>>
{
    public async Task<Result<IReadOnlyList<AgentRank>>> Handle(GetAgentsOnDutyQuery query, CancellationToken ct)
    {
        var agents = await repository.GetAgentsOnDutyAsync(ct);
        return Result.Success(agents);
    }
}

// ── Get floor duty schedule ────────────────────────────────────────────────

public sealed record GetFloorDutyScheduleQuery
    : IRequest<Result<IReadOnlyList<FloorDuty>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(10);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["floor-duty-schedule"];
}

public sealed class GetFloorDutyScheduleQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetFloorDutyScheduleQuery, Result<IReadOnlyList<FloorDuty>>>
{
    public async Task<Result<IReadOnlyList<FloorDuty>>> Handle(GetFloorDutyScheduleQuery query, CancellationToken ct)
    {
        var schedule = await repository.GetFloorDutyScheduleAsync(ct);
        return Result.Success(schedule);
    }
}

// ── Get agents ranked ──────────────────────────────────────────────────────

public sealed record GetAgentsRankedQuery(int IdLead)
    : IRequest<Result<IReadOnlyList<AgentRank>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}:agents-ranked"];
}

public sealed class GetAgentsRankedQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetAgentsRankedQuery, Result<IReadOnlyList<AgentRank>>>
{
    public async Task<Result<IReadOnlyList<AgentRank>>> Handle(GetAgentsRankedQuery query, CancellationToken ct)
    {
        var agents = await repository.GetAgentsRankedAsync(query.IdLead, ct);
        return Result.Success(agents);
    }
}
