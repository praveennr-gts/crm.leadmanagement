using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

// ── Reassign lead ──────────────────────────────────────────────────────────

public sealed record ReassignLeadCommand(int IdLead, int IdAgent)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}", "leads"];
}

public sealed class ReassignLeadCommandHandler(ILeadRepository repository)
    : IRequestHandler<ReassignLeadCommand, Result>
{
    public async Task<Result> Handle(ReassignLeadCommand cmd, CancellationToken ct)
    {
        await repository.ReassignAsync(cmd.IdLead, cmd.IdAgent, ct);
        return Result.Success();
    }
}

// ── Update lead status ─────────────────────────────────────────────────────

public sealed record UpdateLeadStatusCommand(int IdLead, int IdStatus, string? Note)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}", "leads"];
}

public sealed class UpdateLeadStatusCommandHandler(ILeadRepository repository)
    : IRequestHandler<UpdateLeadStatusCommand, Result>
{
    public async Task<Result> Handle(UpdateLeadStatusCommand cmd, CancellationToken ct)
    {
        await repository.UpdateStatusAsync(cmd.IdLead, cmd.IdStatus, cmd.Note, ct);
        return Result.Success();
    }
}

// ── Forward lead ───────────────────────────────────────────────────────────

public sealed record ForwardLeadCommand(int IdLead, int IdAgent, string? Message)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}", "leads"];
}

public sealed class ForwardLeadCommandHandler(ILeadRepository repository)
    : IRequestHandler<ForwardLeadCommand, Result>
{
    public async Task<Result> Handle(ForwardLeadCommand cmd, CancellationToken ct)
    {
        await repository.ForwardAsync(cmd.IdLead, cmd.IdAgent, cmd.Message, ct);
        return Result.Success();
    }
}

// ── Request lead update ────────────────────────────────────────────────────

public sealed record RequestLeadUpdateCommand(int IdLead)
    : IRequest<Result>, ITransactional;

public sealed class RequestLeadUpdateCommandHandler(ILeadRepository repository)
    : IRequestHandler<RequestLeadUpdateCommand, Result>
{
    public async Task<Result> Handle(RequestLeadUpdateCommand cmd, CancellationToken ct)
    {
        await repository.RequestUpdateAsync(cmd.IdLead, ct);
        return Result.Success();
    }
}

// ── Reply to lead update request ───────────────────────────────────────────

public sealed record ReplyToLeadUpdateRequestCommand(int IdLead, string Reply)
    : IRequest<Result>;

public sealed class ReplyToLeadUpdateRequestCommandHandler(ILeadRepository repository)
    : IRequestHandler<ReplyToLeadUpdateRequestCommand, Result>
{
    public async Task<Result> Handle(ReplyToLeadUpdateRequestCommand cmd, CancellationToken ct)
    {
        await repository.ReplyToUpdateRequestAsync(cmd.IdLead, cmd.Reply, ct);
        return Result.Success();
    }
}
