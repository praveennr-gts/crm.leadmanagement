using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Contacts;

// ── Bulk delete ────────────────────────────────────────────────────────────

public sealed record BulkDeleteContactsCommand(int[] IdContacts, bool MarkAsSpam)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class BulkDeleteContactsCommandHandler(IContactRepository repository)
    : IRequestHandler<BulkDeleteContactsCommand, Result>
{
    public async Task<Result> Handle(BulkDeleteContactsCommand cmd, CancellationToken ct)
    {
        await repository.BulkDeleteAsync(cmd.IdContacts, cmd.MarkAsSpam, ct);
        return Result.Success();
    }
}

// ── Bulk update status ─────────────────────────────────────────────────────

public sealed record BulkUpdateContactStatusCommand(int[] IdContacts, int IdContactStatus)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class BulkUpdateContactStatusCommandHandler(IContactRepository repository)
    : IRequestHandler<BulkUpdateContactStatusCommand, Result>
{
    public async Task<Result> Handle(BulkUpdateContactStatusCommand cmd, CancellationToken ct)
    {
        await repository.BulkUpdateStatusAsync(cmd.IdContacts, cmd.IdContactStatus, ct);
        return Result.Success();
    }
}

// ── Bulk update types ──────────────────────────────────────────────────────

public sealed record BulkUpdateContactTypesCommand(int[] IdContacts, int[] IdContactTypes)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class BulkUpdateContactTypesCommandHandler(IContactRepository repository)
    : IRequestHandler<BulkUpdateContactTypesCommand, Result>
{
    public async Task<Result> Handle(BulkUpdateContactTypesCommand cmd, CancellationToken ct)
    {
        await repository.BulkUpdateTypesAsync(cmd.IdContacts, cmd.IdContactTypes, ct);
        return Result.Success();
    }
}

// ── Bulk update agent ──────────────────────────────────────────────────────

public sealed record BulkUpdateContactAgentCommand(int[] IdContacts, string IdAgent)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class BulkUpdateContactAgentCommandHandler(IContactRepository repository)
    : IRequestHandler<BulkUpdateContactAgentCommand, Result>
{
    public async Task<Result> Handle(BulkUpdateContactAgentCommand cmd, CancellationToken ct)
    {
        await repository.BulkUpdateAgentAsync(cmd.IdContacts, cmd.IdAgent, ct);
        return Result.Success();
    }
}

// ── Bulk update shared agent ───────────────────────────────────────────────

public sealed record BulkUpdateContactSharedAgentCommand(int[] IdContacts, int[] IdAppUsers)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => ["contacts"];
}

public sealed class BulkUpdateContactSharedAgentCommandHandler(IContactRepository repository)
    : IRequestHandler<BulkUpdateContactSharedAgentCommand, Result>
{
    public async Task<Result> Handle(BulkUpdateContactSharedAgentCommand cmd, CancellationToken ct)
    {
        await repository.BulkUpdateSharedAgentAsync(cmd.IdContacts, cmd.IdAppUsers, ct);
        return Result.Success();
    }
}

// ── Bulk sync ──────────────────────────────────────────────────────────────

public sealed record BulkSyncContactsCommand(int[] IdContacts) : IRequest<Result>;

public sealed class BulkSyncContactsCommandHandler(IContactRepository repository)
    : IRequestHandler<BulkSyncContactsCommand, Result>
{
    public async Task<Result> Handle(BulkSyncContactsCommand cmd, CancellationToken ct)
    {
        await repository.BulkSyncAsync(cmd.IdContacts, ct);
        return Result.Success();
    }
}
