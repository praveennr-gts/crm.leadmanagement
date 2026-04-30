using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

// ── Start routing ──────────────────────────────────────────────────────────

public sealed record StartLeadRoutingCommand(int IdLead)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}:routing"];
}

public sealed class StartLeadRoutingCommandHandler(ILeadRepository repository)
    : IRequestHandler<StartLeadRoutingCommand, Result>
{
    public async Task<Result> Handle(StartLeadRoutingCommand cmd, CancellationToken ct)
    {
        await repository.StartRoutingAsync(cmd.IdLead, ct);
        return Result.Success();
    }
}

// ── Update routing ─────────────────────────────────────────────────────────

public sealed record UpdateLeadRoutingCommand(int IdLead, LeadRouting Routing)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}:routing"];
}

public sealed class UpdateLeadRoutingCommandHandler(ILeadRepository repository)
    : IRequestHandler<UpdateLeadRoutingCommand, Result>
{
    public async Task<Result> Handle(UpdateLeadRoutingCommand cmd, CancellationToken ct)
    {
        await repository.UpdateRoutingAsync(cmd.IdLead, cmd.Routing, ct);
        return Result.Success();
    }
}

// ── Request floor duty ─────────────────────────────────────────────────────

public sealed record RequestFloorDutyCommand(int IdAgent, DateTimeOffset StartTime, DateTimeOffset EndTime)
    : IRequest<Result>, ITransactional;

public sealed class RequestFloorDutyCommandHandler(ILeadRepository repository)
    : IRequestHandler<RequestFloorDutyCommand, Result>
{
    public async Task<Result> Handle(RequestFloorDutyCommand cmd, CancellationToken ct)
    {
        await repository.RequestFloorDutyAsync(cmd.IdAgent, cmd.StartTime, cmd.EndTime, ct);
        return Result.Success();
    }
}
