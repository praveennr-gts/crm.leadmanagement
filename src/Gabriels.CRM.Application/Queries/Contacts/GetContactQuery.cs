using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Exceptions;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

/// <summary>Replaces ContactsBL.GetContactAsync() — cacheable query.</summary>
public sealed record GetContactQuery(int IdContact)
    : IRequest<Result<Contact>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
    public IReadOnlyList<string> Tags => [$"contact:{IdContact}", "contacts"];
}

public sealed class GetContactQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactQuery, Result<Contact>>
{
    public async Task<Result<Contact>> Handle(GetContactQuery query, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(query.IdContact, ct)
            ?? throw new NotFoundException(nameof(Contact), query.IdContact);

        return Result.Success(contact);
    }
}
