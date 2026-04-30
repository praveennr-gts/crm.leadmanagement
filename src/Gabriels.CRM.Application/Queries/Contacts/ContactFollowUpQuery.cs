using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

public sealed record GetContactFollowUpQuery(ContactFollowUpFilter Filter)
    : IRequest<Result<PagedResult<ContactFollowUp>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(2);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["contact-followup"];
}

public sealed class GetContactFollowUpQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactFollowUpQuery, Result<PagedResult<ContactFollowUp>>>
{
    public async Task<Result<PagedResult<ContactFollowUp>>> Handle(GetContactFollowUpQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.GetFollowUpAsync(query.Filter, ct);
        return Result.Success(new PagedResult<ContactFollowUp> { Items = items, TotalCount = total });
    }
}
