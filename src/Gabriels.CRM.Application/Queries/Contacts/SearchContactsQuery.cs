using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

public sealed record SearchContactsQuery : IRequest<Result<PagedResult<Contact>>>, ICacheable
{
    public required ContactSearchFilter Filter { get; init; }
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(2);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromSeconds(30);
    public IReadOnlyList<string> Tags => ["contacts"];
}

public sealed class SearchContactsQueryHandler(IContactRepository repository)
    : IRequestHandler<SearchContactsQuery, Result<PagedResult<Contact>>>
{
    public async Task<Result<PagedResult<Contact>>> Handle(SearchContactsQuery query, CancellationToken ct)
    {
        var result = await repository.SearchAsync(query.Filter, ct);
        return Result.Success(result);
    }
}
