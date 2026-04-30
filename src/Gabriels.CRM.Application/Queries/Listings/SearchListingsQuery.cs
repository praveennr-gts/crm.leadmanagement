using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Listings;

public sealed record SearchListingsQuery : IRequest<Result<PagedResult<Listing>>>, ICacheable
{
    public int IdWebsite { get; init; }
    public string? Query { get; init; }
    public string? Status { get; init; }
    public string? Channel { get; init; }
    public string? PropertyType { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int? IdAgent { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;

    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => ["listings"];
}

public sealed class SearchListingsQueryHandler(IListingRepository repository)
    : IRequestHandler<SearchListingsQuery, Result<PagedResult<Listing>>>
{
    public async Task<Result<PagedResult<Listing>>> Handle(SearchListingsQuery query, CancellationToken ct)
    {
        var filter = new ListingSearchFilter
        {
            IdWebsite = query.IdWebsite,
            Query = query.Query,
            Status = query.Status,
            Channel = query.Channel,
            PropertyType = query.PropertyType,
            MinPrice = query.MinPrice,
            MaxPrice = query.MaxPrice,
            IdAgent = query.IdAgent,
            Page = query.Page,
            PageSize = query.PageSize
        };

        var result = await repository.SearchAsync(filter, ct);
        return Result.Success(result);
    }
}
