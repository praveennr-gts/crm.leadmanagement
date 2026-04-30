using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Deals;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Deals;

// ── Get deals ─────────────────────────────────────────────────────────────

public sealed record GetDealsQuery(DealFilter Filter)
    : IRequest<Result<IReadOnlyList<Deal>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"deals:{Filter.IdAppUser}"];
}

public sealed class GetDealsQueryHandler(IDealsRepository repository)
    : IRequestHandler<GetDealsQuery, Result<IReadOnlyList<Deal>>>
{
    public async Task<Result<IReadOnlyList<Deal>>> Handle(GetDealsQuery query, CancellationToken ct)
    {
        var deals = await repository.GetDealsAsync(query.Filter, ct);
        return Result.Success(deals);
    }
}

// ── Get deals by lead ─────────────────────────────────────────────────────

public sealed record GetDealsByLeadQuery(int IdLead)
    : IRequest<Result<IReadOnlyList<Deal>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"deals:lead:{IdLead}"];
}

public sealed class GetDealsByLeadQueryHandler(IDealsRepository repository)
    : IRequestHandler<GetDealsByLeadQuery, Result<IReadOnlyList<Deal>>>
{
    public async Task<Result<IReadOnlyList<Deal>>> Handle(GetDealsByLeadQuery query, CancellationToken ct)
    {
        var deals = await repository.GetDealsByLeadAsync(query.IdLead, ct);
        return Result.Success(deals);
    }
}

// ── Get deal by id ────────────────────────────────────────────────────────

public sealed record GetDealByIdQuery(int IdDeal)
    : IRequest<Result<Deal?>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"deal:{IdDeal}"];
}

public sealed class GetDealByIdQueryHandler(IDealsRepository repository)
    : IRequestHandler<GetDealByIdQuery, Result<Deal?>>
{
    public async Task<Result<Deal?>> Handle(GetDealByIdQuery query, CancellationToken ct)
    {
        var deal = await repository.GetDealByIdAsync(query.IdDeal, ct);
        return Result.Success(deal);
    }
}

// ── Get deal types + statuses ─────────────────────────────────────────────

public sealed record GetDealTypesStatusesQuery : IRequest<Result<IReadOnlyList<DealType>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["deal-types-statuses"];
}

public sealed class GetDealTypesStatusesQueryHandler(IDealsRepository repository)
    : IRequestHandler<GetDealTypesStatusesQuery, Result<IReadOnlyList<DealType>>>
{
    public async Task<Result<IReadOnlyList<DealType>>> Handle(GetDealTypesStatusesQuery query, CancellationToken ct)
    {
        var types = await repository.GetDealTypesStatusesAsync(ct);
        return Result.Success(types);
    }
}

// ── Get deal sides ────────────────────────────────────────────────────────

public sealed record GetDealSidesQuery : IRequest<Result<IReadOnlyList<DealSide>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(24);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromHours(1);
    public IReadOnlyList<string> Tags => ["deal-sides"];
}

public sealed class GetDealSidesQueryHandler(IDealsRepository repository)
    : IRequestHandler<GetDealSidesQuery, Result<IReadOnlyList<DealSide>>>
{
    public async Task<Result<IReadOnlyList<DealSide>>> Handle(GetDealSidesQuery query, CancellationToken ct)
    {
        var sides = await repository.GetDealSidesAsync(ct);
        return Result.Success(sides);
    }
}

// ── Get testimonials ──────────────────────────────────────────────────────

public sealed record GetTestimonialsQuery(int IdDeal)
    : IRequest<Result<IReadOnlyList<Deal>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"deal:{IdDeal}:testimonials"];
}

public sealed class GetTestimonialsQueryHandler(IDealsRepository repository)
    : IRequestHandler<GetTestimonialsQuery, Result<IReadOnlyList<Deal>>>
{
    public async Task<Result<IReadOnlyList<Deal>>> Handle(GetTestimonialsQuery query, CancellationToken ct)
    {
        var testimonials = await repository.GetTestimonialsAsync(query.IdDeal, ct);
        return Result.Success(testimonials);
    }
}
