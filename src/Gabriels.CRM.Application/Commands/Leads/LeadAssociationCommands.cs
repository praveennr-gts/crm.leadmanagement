using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

// ── Delete record association ──────────────────────────────────────────────

public sealed record DeleteLeadRecordAssociationCommand(int IdLead, int IdRecord)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}"];
}

public sealed class DeleteLeadRecordAssociationCommandHandler(ILeadRepository repository)
    : IRequestHandler<DeleteLeadRecordAssociationCommand, Result>
{
    public async Task<Result> Handle(DeleteLeadRecordAssociationCommand cmd, CancellationToken ct)
    {
        await repository.DeleteRecordAssociationAsync(cmd.IdLead, cmd.IdRecord, ct);
        return Result.Success();
    }
}

// ── Add listing association ────────────────────────────────────────────────

public sealed record AddLeadListingAssociationCommand(int IdLead, int IdListing)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}"];
}

public sealed class AddLeadListingAssociationCommandHandler(ILeadRepository repository)
    : IRequestHandler<AddLeadListingAssociationCommand, Result>
{
    public async Task<Result> Handle(AddLeadListingAssociationCommand cmd, CancellationToken ct)
    {
        await repository.AddListingAssociationAsync(cmd.IdLead, cmd.IdListing, ct);
        return Result.Success();
    }
}
