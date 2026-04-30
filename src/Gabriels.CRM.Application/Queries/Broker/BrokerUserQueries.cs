using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.Authorization;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Broker;

// ── Get users paged ───────────────────────────────────────────────────────

public sealed record GetBrokerUsersQuery(
    int IdWebsite,
    string? Search,
    string? Role,
    bool? IsActive,
    int Page,
    int PageSize)
    : IRequest<Result<PagedResult<AppUser>>>;

public sealed class GetBrokerUsersQueryHandler(IBrokerUserRepository repository)
    : IRequestHandler<GetBrokerUsersQuery, Result<PagedResult<AppUser>>>
{
    public async Task<Result<PagedResult<AppUser>>> Handle(GetBrokerUsersQuery query, CancellationToken ct)
    {
        var filter = new BrokerUsersFilter
        {
            IdWebsite = query.IdWebsite,
            Search = query.Search,
            Role = query.Role,
            IsActive = query.IsActive,
            Page = query.Page,
            PageSize = query.PageSize
        };
        var result = await repository.GetUsersAsync(filter, ct);
        return Result.Success(result);
    }
}

// ── Get single user ───────────────────────────────────────────────────────

public sealed record GetBrokerUserByIdQuery(int IdUser) : IRequest<Result<AppUser?>>;

public sealed class GetBrokerUserByIdQueryHandler(IBrokerUserRepository repository)
    : IRequestHandler<GetBrokerUserByIdQuery, Result<AppUser?>>
{
    public async Task<Result<AppUser?>> Handle(GetBrokerUserByIdQuery query, CancellationToken ct)
    {
        var user = await repository.GetUserByIdAsync(query.IdUser, ct);
        return Result.Success(user);
    }
}

// ── Get user permissions ──────────────────────────────────────────────────

public sealed record GetUserPermissionsQuery(int IdUser)
    : IRequest<Result<IReadOnlyList<Permission>>>;

public sealed class GetUserPermissionsQueryHandler(IBrokerUserRepository repository)
    : IRequestHandler<GetUserPermissionsQuery, Result<IReadOnlyList<Permission>>>
{
    public async Task<Result<IReadOnlyList<Permission>>> Handle(GetUserPermissionsQuery query, CancellationToken ct)
    {
        var permissions = await repository.GetUserPermissionsAsync(query.IdUser, ct);
        return Result.Success(permissions);
    }
}
