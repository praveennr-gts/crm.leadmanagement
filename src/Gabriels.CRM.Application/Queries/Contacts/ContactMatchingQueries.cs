using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

public sealed record GetContactMatchedListingsQuery(ContactMatchedListingsFilter Filter)
    : IRequest<Result<PagedResult<ContactListing>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["contact-matched-listings"];
}

internal sealed class GetContactMatchedListingsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactMatchedListingsQuery, Result<PagedResult<ContactListing>>>
{
    public async Task<Result<PagedResult<ContactListing>>> Handle(GetContactMatchedListingsQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.GetMatchedListingsAsync(query.Filter, ct);
        return Result.Success(new PagedResult<ContactListing> { Items = items, TotalCount = total });
    }
}

public sealed record GetMatchingBuyersQuery(int IdContact) : IRequest<Result<IReadOnlyList<Contact>>>;

internal sealed class GetMatchingBuyersHandler(IContactRepository repo)
    : IRequestHandler<GetMatchingBuyersQuery, Result<IReadOnlyList<Contact>>>
{
    public async Task<Result<IReadOnlyList<Contact>>> Handle(GetMatchingBuyersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Contact>>.Success(await repo.GetMatchingBuyersAsync(req.IdContact, ct));
}

public sealed record GetMatchingRentersQuery(int IdContact) : IRequest<Result<IReadOnlyList<Contact>>>;

internal sealed class GetMatchingRentersHandler(IContactRepository repo)
    : IRequestHandler<GetMatchingRentersQuery, Result<IReadOnlyList<Contact>>>
{
    public async Task<Result<IReadOnlyList<Contact>>> Handle(GetMatchingRentersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Contact>>.Success(await repo.GetMatchingRentersAsync(req.IdContact, ct));
}

public sealed record GetCrossAgentMatchingBuyersQuery(int? IdListing) : IRequest<Result<IReadOnlyList<AgentMatchingResidentialBuyers>>>;

internal sealed class GetCrossAgentMatchingBuyersHandler(IContactRepository repo)
    : IRequestHandler<GetCrossAgentMatchingBuyersQuery, Result<IReadOnlyList<AgentMatchingResidentialBuyers>>>
{
    public async Task<Result<IReadOnlyList<AgentMatchingResidentialBuyers>>> Handle(GetCrossAgentMatchingBuyersQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AgentMatchingResidentialBuyers>>.Success(await repo.GetCrossAgentMatchingBuyersAsync(req.IdListing, ct));
}
