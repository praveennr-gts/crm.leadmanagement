using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Entities.Listings;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Broker;

// â”€â”€ Get agents paged â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerAgentsQuery(
    int IdWebsite,
    string? Search,
    int? IdOffice,
    bool? IsActive,
    int Page,
    int PageSize)
    : IRequest<Result<PagedResult<Agent>>>;

public sealed class GetBrokerAgentsQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetBrokerAgentsQuery, Result<PagedResult<Agent>>>
{
    public async Task<Result<PagedResult<Agent>>> Handle(GetBrokerAgentsQuery query, CancellationToken ct)
    {
        var filter = new BrokerAgentsFilter
        {
            IdWebsite = query.IdWebsite,
            Search = query.Search,
            IdOffice = query.IdOffice,
            IsActive = query.IsActive,
            Page = query.Page,
            PageSize = query.PageSize
        };
        var result = await repository.GetAgentsAsync(filter, ct);
        return Result.Success(result);
    }
}

// â”€â”€ Get single agent â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerAgentByIdQuery(int IdAgent) : IRequest<Result<Agent?>>;

public sealed class GetBrokerAgentByIdQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetBrokerAgentByIdQuery, Result<Agent?>>
{
    public async Task<Result<Agent?>> Handle(GetBrokerAgentByIdQuery query, CancellationToken ct)
    {
        var agent = await repository.GetAgentByIdAsync(query.IdAgent, ct);
        return Result.Success(agent);
    }
}

// â”€â”€ Get agent stats â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentStatsQuery(int IdAgent, DateOnly? From, DateOnly? To)
    : IRequest<Result<AgentStats?>>;

public sealed class GetAgentStatsQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentStatsQuery, Result<AgentStats?>>
{
    public async Task<Result<AgentStats?>> Handle(GetAgentStatsQuery query, CancellationToken ct)
    {
        var stats = await repository.GetAgentStatsAsync(query.IdAgent, query.From, query.To, ct);
        return Result.Success(stats);
    }
}

// â”€â”€ Get agent listings â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentListingsQuery(int IdAgent, int Page, int PageSize)
    : IRequest<Result<PagedResult<Listing>>>;

public sealed class GetAgentListingsQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentListingsQuery, Result<PagedResult<Listing>>>
{
    public async Task<Result<PagedResult<Listing>>> Handle(GetAgentListingsQuery query, CancellationToken ct)
    {
        var result = await repository.GetAgentListingsAsync(query.IdAgent, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}

// â”€â”€ Get agent contacts â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentContactsQuery(int IdAgent, int Page, int PageSize)
    : IRequest<Result<PagedResult<Contact>>>;

public sealed class GetAgentContactsQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentContactsQuery, Result<PagedResult<Contact>>>
{
    public async Task<Result<PagedResult<Contact>>> Handle(GetAgentContactsQuery query, CancellationToken ct)
    {
        var result = await repository.GetAgentContactsAsync(query.IdAgent, query.Page, query.PageSize, ct);
        return Result.Success(result);
    }
}

// â”€â”€ Get agent website default payload â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentWebsiteDefaultPayloadQuery(int IdWebsite)
    : IRequest<Result<string?>>, ICacheable
{
    public string CacheKey => $"agent-website-payload:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromHours(1);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(10);
    public IReadOnlyList<string> Tags => [$"agent-website-payload:{IdWebsite}"];
}

public sealed class GetAgentWebsiteDefaultPayloadQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentWebsiteDefaultPayloadQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetAgentWebsiteDefaultPayloadQuery query, CancellationToken ct)
    {
        var payload = await repository.GetAgentWebsiteDefaultPayloadAsync(query.IdWebsite, ct);
        return Result.Success(payload);
    }
}

// â”€â”€ Get agent website plan â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentWebsitePlanQuery(int IdAgent) : IRequest<Result<string?>>;

public sealed class GetAgentWebsitePlanQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentWebsitePlanQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetAgentWebsitePlanQuery query, CancellationToken ct)
    {
        var plan = await repository.GetAgentWebsitePlanAsync(query.IdAgent, ct);
        return Result.Success(plan);
    }
}

// â”€â”€ Get agent homepage templates â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentHomePageTemplatesQuery(int IdAgent, int? IdCategory)
    : IRequest<Result<IReadOnlyList<HomePageTemplate>>>, ICacheable
{
    public string CacheKey => $"agent-hptemplates:{IdAgent}:{IdCategory}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(15);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(2);
    public IReadOnlyList<string> Tags => [$"agent-hptemplates:{IdAgent}"];
}

public sealed class GetAgentHomePageTemplatesQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentHomePageTemplatesQuery, Result<IReadOnlyList<HomePageTemplate>>>
{
    public async Task<Result<IReadOnlyList<HomePageTemplate>>> Handle(GetAgentHomePageTemplatesQuery query, CancellationToken ct)
    {
        var templates = await repository.GetAgentHomePageTemplatesAsync(query.IdAgent, query.IdCategory, ct);
        return Result.Success(templates);
    }
}

// â”€â”€ Get agent homepage template by id â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetAgentHomePageTemplateByIdQuery(int IdAgent, int IdTemplate)
    : IRequest<Result<HomePageTemplate?>>;

public sealed class GetAgentHomePageTemplateByIdQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetAgentHomePageTemplateByIdQuery, Result<HomePageTemplate?>>
{
    public async Task<Result<HomePageTemplate?>> Handle(GetAgentHomePageTemplateByIdQuery query, CancellationToken ct)
    {
        var template = await repository.GetAgentHomePageTemplateByIdAsync(query.IdAgent, query.IdTemplate, ct);
        return Result.Success(template);
    }
}

// â”€â”€ Get active agent homepage template â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetActiveAgentHomePageTemplateQuery(int IdAgent)
    : IRequest<Result<HomePageTemplate?>>;

public sealed class GetActiveAgentHomePageTemplateQueryHandler(IBrokerAgentRepository repository)
    : IRequestHandler<GetActiveAgentHomePageTemplateQuery, Result<HomePageTemplate?>>
{
    public async Task<Result<HomePageTemplate?>> Handle(GetActiveAgentHomePageTemplateQuery query, CancellationToken ct)
    {
        var template = await repository.GetActiveAgentHomePageTemplateAsync(query.IdAgent, ct);
        return Result.Success(template);
    }
}

