using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Leads;

// ── Add referral ───────────────────────────────────────────────────────────

public sealed record AddLeadReferralCommand(LeadReferral Referral)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{Referral.IdLead}:referrals", "lead-referrals"];
}

public sealed class AddLeadReferralCommandHandler(ILeadRepository repository)
    : IRequestHandler<AddLeadReferralCommand, Result>
{
    public async Task<Result> Handle(AddLeadReferralCommand cmd, CancellationToken ct)
    {
        await repository.AddReferralAsync(cmd.Referral, ct);
        return Result.Success();
    }
}

// ── Delete referral ────────────────────────────────────────────────────────

public sealed record DeleteLeadReferralCommand(int IdLead, int IdReferral)
    : IRequest<Result>, ITransactional, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"lead:{IdLead}:referrals", "lead-referrals"];
}

public sealed class DeleteLeadReferralCommandHandler(ILeadRepository repository)
    : IRequestHandler<DeleteLeadReferralCommand, Result>
{
    public async Task<Result> Handle(DeleteLeadReferralCommand cmd, CancellationToken ct)
    {
        await repository.DeleteReferralAsync(cmd.IdReferral, ct);
        return Result.Success();
    }
}
