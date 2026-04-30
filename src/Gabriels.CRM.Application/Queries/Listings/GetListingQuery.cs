using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Listings;

public sealed record GetListingQuery(int IdListing) : IRequest<Result<Listing>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => [$"listing:{IdListing}", "listings"];
}

public sealed class GetListingQueryHandler(IListingRepository repository)
    : IRequestHandler<GetListingQuery, Result<Listing>>
{
    public async Task<Result<Listing>> Handle(GetListingQuery query, CancellationToken ct)
    {
        var listing = await repository.GetByIdAsync(query.IdListing, ct)
            ?? throw new NotFoundException(nameof(Listing), query.IdListing);

        return Result.Success(listing);
    }
}
