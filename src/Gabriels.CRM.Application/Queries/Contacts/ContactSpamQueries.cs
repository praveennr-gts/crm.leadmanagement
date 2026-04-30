using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Contacts;

// ── Get spam emails ────────────────────────────────────────────────────────

public sealed record GetSpamEmailsQuery(SpamEmailFilter Filter)
    : IRequest<Result<PagedResult<SpamEmail>>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => ["spam-emails"];
}

public sealed class GetSpamEmailsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetSpamEmailsQuery, Result<PagedResult<SpamEmail>>>
{
    public async Task<Result<PagedResult<SpamEmail>>> Handle(GetSpamEmailsQuery query, CancellationToken ct)
    {
        var (items, total) = await repository.GetSpamEmailsAsync(query.Filter, ct);
        return Result.Success(new PagedResult<SpamEmail> { Items = items, TotalCount = total });
    }
}

// ── Check is spam ──────────────────────────────────────────────────────────

public sealed record CheckContactIsSpamQuery(int IdContact)
    : IRequest<Result<bool>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public TimeSpan? LocalCacheDuration => null;
    public IReadOnlyList<string> Tags => [$"contact:{IdContact}:spam"];
}

public sealed class CheckContactIsSpamQueryHandler(IContactRepository repository)
    : IRequestHandler<CheckContactIsSpamQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(CheckContactIsSpamQuery query, CancellationToken ct)
    {
        var isSpam = await repository.CheckIsSpamAsync(query.IdContact, ct);
        return Result.Success(isSpam);
    }
}
