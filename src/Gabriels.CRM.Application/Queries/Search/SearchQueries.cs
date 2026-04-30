using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.QuickSearch;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Search;

// ── Get quick search configuration ───────────────────────────────────────

public sealed record GetQuickSearchConfigurationQuery(int IdAppUser)
    : IRequest<Result<QuickSearchConfiguration>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromHours(1);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(10);
    public IReadOnlyList<string> Tags => [$"search-config:{IdAppUser}"];
}

public sealed class GetQuickSearchConfigurationQueryHandler(ISearchRepository repository)
    : IRequestHandler<GetQuickSearchConfigurationQuery, Result<QuickSearchConfiguration>>
{
    public async Task<Result<QuickSearchConfiguration>> Handle(GetQuickSearchConfigurationQuery query, CancellationToken ct)
    {
        var config = await repository.GetQuickSearchConfigurationAsync(query.IdAppUser, ct);
        return Result.Success(config);
    }
}

// ── Quick search ──────────────────────────────────────────────────────────

public sealed record GetQuickSearchResultsQuery(string Term, int IdAppUser)
    : IRequest<Result<QuickSearchResult>>;

public sealed class GetQuickSearchResultsQueryHandler(ISearchRepository repository)
    : IRequestHandler<GetQuickSearchResultsQuery, Result<QuickSearchResult>>
{
    public async Task<Result<QuickSearchResult>> Handle(GetQuickSearchResultsQuery query, CancellationToken ct)
    {
        var result = await repository.SearchAsync(query.Term, query.IdAppUser, ct);
        return Result.Success(result);
    }
}
