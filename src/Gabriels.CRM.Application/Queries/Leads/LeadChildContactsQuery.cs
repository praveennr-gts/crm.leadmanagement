using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Leads;

public sealed record GetLeadChildContactsQuery(int IdLead)
    : IRequest<Result<IReadOnlyList<Contact>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"lead:{IdLead}:contacts"];
}

public sealed class GetLeadChildContactsQueryHandler(ILeadRepository repository)
    : IRequestHandler<GetLeadChildContactsQuery, Result<IReadOnlyList<Contact>>>
{
    public async Task<Result<IReadOnlyList<Contact>>> Handle(GetLeadChildContactsQuery query, CancellationToken ct)
    {
        var contacts = await repository.GetChildContactsAsync(query.IdLead, ct);
        return Result.Success(contacts);
    }
}
