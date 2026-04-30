using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Leads;

// ── Get referrals for a lead ───────────────────────────────────────────────

public sealed record GetLeadReferralsQuery(int IdLead)
    : IRequest<Result<IReadOnlyList<LeadReferral>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}:referrals"];
}

public sealed class GetLeadReferralsQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadReferralsQuery, Result<IReadOnlyList<LeadReferral>>>
{
    public async Task<Result<IReadOnlyList<LeadReferral>>> Handle(GetLeadReferralsQuery query, CancellationToken ct)
    {
        var referrals = await repository.GetReferralsAsync(query.IdLead, ct);
        return Result.Success(referrals);
    }
}

// ── Get all referrals (paginated) ──────────────────────────────────────────

public sealed record GetAllLeadReferralsQuery(LeadReferralFilter Filter)
    : IRequest<Result<PagedResult<LeadReferral>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["lead-referrals"];
}

public sealed class GetAllLeadReferralsQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetAllLeadReferralsQuery, Result<PagedResult<LeadReferral>>>
{
    public async Task<Result<PagedResult<LeadReferral>>> Handle(GetAllLeadReferralsQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.GetAllReferralsAsync(query.Filter, ct);
        return Result.Success(new PagedResult<LeadReferral> { Items = items, TotalCount = total });
    }
}

// ── Get referral sources ───────────────────────────────────────────────────

public sealed record GetLeadReferralSourcesQuery
    : IRequest<Result<IReadOnlyList<LeadReferralSources>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["lead-referral-sources"];
}

public sealed class GetLeadReferralSourcesQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadReferralSourcesQuery, Result<IReadOnlyList<LeadReferralSources>>>
{
    public async Task<Result<IReadOnlyList<LeadReferralSources>>> Handle(GetLeadReferralSourcesQuery query, CancellationToken ct)
    {
        var sources = await repository.GetReferralSourcesAsync(ct);
        return Result.Success(sources);
    }
}
