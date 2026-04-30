using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

public sealed record GetContactAssignmentInfoQuery(ContactAssignmentFilter Filter)
    : IRequest<Result<PagedResult<ContactAssignment>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["contact-assignments"];
}

public sealed class GetContactAssignmentInfoQueryHandler(IContactRepository repository)
    : IRequestHandler<GetContactAssignmentInfoQuery, Result<PagedResult<ContactAssignment>>>
{
    public async Task<Result<PagedResult<ContactAssignment>>> Handle(GetContactAssignmentInfoQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.GetAssignmentInfoAsync(query.Filter, ct);
        return Result.Success(new PagedResult<ContactAssignment> { Items = items, TotalCount = total });
    }
}
