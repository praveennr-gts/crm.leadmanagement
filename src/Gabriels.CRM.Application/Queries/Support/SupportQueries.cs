using Gabriels.CRM.Domain.Entities.Support;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Support;

// ── Configuration ──────────────────────────────────────────────────────────

public sealed record GetTicketsConfigurationQuery : IRequest<Result<string?>>;

public sealed class GetTicketsConfigurationQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetTicketsConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetTicketsConfigurationQuery _, CancellationToken ct)
        => Result.Success(await repository.GetConfigurationAsync(ct));
}

// ── Tickets ────────────────────────────────────────────────────────────────

public sealed record GetSupportTicketsQuery : IRequest<Result<IReadOnlyList<SupportTicket>>>;

public sealed class GetSupportTicketsQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetSupportTicketsQuery, Result<IReadOnlyList<SupportTicket>>>
{
    public async Task<Result<IReadOnlyList<SupportTicket>>> Handle(GetSupportTicketsQuery _, CancellationToken ct)
        => Result.Success(await repository.GetTicketsAsync(ct));
}

public sealed record GetTicketByIdQuery(int IdTicket) : IRequest<Result<SupportTicket?>>;

public sealed class GetTicketByIdQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetTicketByIdQuery, Result<SupportTicket?>>
{
    public async Task<Result<SupportTicket?>> Handle(GetTicketByIdQuery query, CancellationToken ct)
        => Result.Success(await repository.GetTicketByIdAsync(query.IdTicket, ct));
}

public sealed record SearchTicketsQuery(string? Term) : IRequest<Result<IReadOnlyList<SupportTicket>>>;

public sealed class SearchTicketsQueryHandler(ISupportRepository repository)
    : IRequestHandler<SearchTicketsQuery, Result<IReadOnlyList<SupportTicket>>>
{
    public async Task<Result<IReadOnlyList<SupportTicket>>> Handle(SearchTicketsQuery query, CancellationToken ct)
        => Result.Success(await repository.SearchTicketsAsync(query.Term, ct));
}

// ── Members ────────────────────────────────────────────────────────────────

public sealed record GetSupportMembersQuery : IRequest<Result<IReadOnlyList<SupportMember>>>;

public sealed class GetSupportMembersQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetSupportMembersQuery, Result<IReadOnlyList<SupportMember>>>
{
    public async Task<Result<IReadOnlyList<SupportMember>>> Handle(GetSupportMembersQuery _, CancellationToken ct)
        => Result.Success(await repository.GetSupportMembersAsync(ct));
}

public sealed record GetRoundRobinUsersQuery : IRequest<Result<IReadOnlyList<RoundRobinUser>>>;

public sealed class GetRoundRobinUsersQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetRoundRobinUsersQuery, Result<IReadOnlyList<RoundRobinUser>>>
{
    public async Task<Result<IReadOnlyList<RoundRobinUser>>> Handle(GetRoundRobinUsersQuery _, CancellationToken ct)
        => Result.Success(await repository.GetRoundRobinUsersAsync(ct));
}

public sealed record GetLoginTokensQuery : IRequest<Result<IReadOnlyList<LoginToken>>>;

public sealed class GetLoginTokensQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetLoginTokensQuery, Result<IReadOnlyList<LoginToken>>>
{
    public async Task<Result<IReadOnlyList<LoginToken>>> Handle(GetLoginTokensQuery _, CancellationToken ct)
        => Result.Success(await repository.GetLoginTokensAsync(ct));
}

// ── SSL ────────────────────────────────────────────────────────────────────

public sealed record GetSslTicketStatusQuery(int IdTicket) : IRequest<Result<SslTicketStatus?>>;

public sealed class GetSslTicketStatusQueryHandler(ISupportRepository repository)
    : IRequestHandler<GetSslTicketStatusQuery, Result<SslTicketStatus?>>
{
    public async Task<Result<SslTicketStatus?>> Handle(GetSslTicketStatusQuery query, CancellationToken ct)
        => Result.Success(await repository.GetSslTicketStatusAsync(query.IdTicket, ct));
}
