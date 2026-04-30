using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Leads;

// ── Get status / type / flag ───────────────────────────────────────────────

public sealed record GetLeadStatusTypeFlagQuery(int IdLead)
    : IRequest<Result<LeadStatusInfo?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}"];
}

public sealed class GetLeadStatusTypeFlagQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadStatusTypeFlagQuery, Result<LeadStatusInfo?>>
{
    public async Task<Result<LeadStatusInfo?>> Handle(GetLeadStatusTypeFlagQuery query, CancellationToken ct)
    {
        var info = await repository.GetStatusTypeFlagAsync(query.IdLead, ct);
        return Result.Success(info);
    }
}

// ── Get customer info ──────────────────────────────────────────────────────

public sealed record GetLeadCustomerInfoQuery(int IdLead)
    : IRequest<Result<Customer?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}:customer"];
}

public sealed class GetLeadCustomerInfoQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadCustomerInfoQuery, Result<Customer?>>
{
    public async Task<Result<Customer?>> Handle(GetLeadCustomerInfoQuery query, CancellationToken ct)
    {
        var customer = await repository.GetCustomerInfoAsync(query.IdLead, ct);
        return Result.Success(customer);
    }
}

// ── Get wizard context ─────────────────────────────────────────────────────

public sealed record GetLeadWizardContextQuery(int IdLead)
    : IRequest<Result<LeadWizardContext?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}:wizard"];
}

public sealed class GetLeadWizardContextQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadWizardContextQuery, Result<LeadWizardContext?>>
{
    public async Task<Result<LeadWizardContext?>> Handle(GetLeadWizardContextQuery query, CancellationToken ct)
    {
        var context = await repository.GetWizardContextAsync(query.IdLead, ct);
        return Result.Success(context);
    }
}
