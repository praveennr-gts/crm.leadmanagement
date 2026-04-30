using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

public sealed record GetContactNotesQuery(int IdContact, int From = 0, int? To = null)
    : IRequest<Result<PagedResult<ContactNote>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"contact:{IdContact}:notes"];
}

public sealed class GetContactNotesQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactNotesQuery, Result<PagedResult<ContactNote>>>
{
    public async Task<Result<PagedResult<ContactNote>>> Handle(GetContactNotesQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.GetNotesAsync(query.IdContact, query.From, query.To, ct);
        return Result.Success(new PagedResult<ContactNote> { Items = items, TotalCount = total });
    }
}
