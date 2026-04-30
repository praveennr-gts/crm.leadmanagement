using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

// ── Get family members ─────────────────────────────────────────────────────

public sealed record GetContactFamilyMembersQuery(int IdContact)
    : IRequest<Result<IReadOnlyList<ContactFamilyMember>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"contact:{IdContact}:family"];
}

public sealed class GetContactFamilyMembersQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactFamilyMembersQuery, Result<IReadOnlyList<ContactFamilyMember>>>
{
    public async Task<Result<IReadOnlyList<ContactFamilyMember>>> Handle(GetContactFamilyMembersQuery query, CancellationToken ct)
    {
        var members = await repository.GetFamilyMembersAsync(query.IdContact, ct);
        return Result.Success(members);
    }
}
