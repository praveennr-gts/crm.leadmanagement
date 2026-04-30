using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Leads;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Leads;

public sealed record SearchLeadsQuery : IRequest<Result<PagedResult<Lead>>>, ICacheable
{
    public int IdContext { get; init; }
    public string? Query { get; init; }
    public int? IdAgent { get; init; }
    public string? Status { get; init; }
    public string? Type { get; init; }
    public string? Source { get; init; }
    public bool IncludeDeleted { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;

    public TimeSpan CacheDuration => TimeSpan.FromMinutes(2);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromSeconds(30);
    public IReadOnlyList<string> Tags => ["leads"];
}

public sealed class SearchLeadsQueryHandler(ILeadRepository repository)
    : IRequestHandler<SearchLeadsQuery, Result<PagedResult<Lead>>>
{
    public async Task<Result<PagedResult<Lead>>> Handle(SearchLeadsQuery query, CancellationToken ct)
    {
        var filter = new LeadSearchFilter
        {
            IdContext = query.IdContext,
            Query = query.Query,
            IdAgent = query.IdAgent,
            Status = query.Status,
            Type = query.Type,
            Source = query.Source,
            IncludeDeleted = query.IncludeDeleted,
            Page = query.Page,
            PageSize = query.PageSize
        };

        var result = await repository.SearchAsync(filter, ct);
        return Result.Success(result);
    }
}
