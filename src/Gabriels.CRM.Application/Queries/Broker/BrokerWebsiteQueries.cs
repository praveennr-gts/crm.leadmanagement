using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Broker;

// â”€â”€ Button state queries â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record IsBrokerPublishButtonEnabledQuery(int IdWebsite) : IRequest<Result<bool>>;

public sealed class IsBrokerPublishButtonEnabledQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<IsBrokerPublishButtonEnabledQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsBrokerPublishButtonEnabledQuery query, CancellationToken ct)
    {
        var enabled = await repository.IsPublishButtonEnabledAsync(query.IdWebsite, ct);
        return Result.Success(enabled);
    }
}

public sealed record IsBrokerPurchaseButtonEnabledQuery(int IdWebsite) : IRequest<Result<bool>>;

public sealed class IsBrokerPurchaseButtonEnabledQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<IsBrokerPurchaseButtonEnabledQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsBrokerPurchaseButtonEnabledQuery query, CancellationToken ct)
    {
        var enabled = await repository.IsPurchaseButtonEnabledAsync(query.IdWebsite, ct);
        return Result.Success(enabled);
    }
}

public sealed record IsBrokerLaunchButtonEnabledQuery(int IdWebsite) : IRequest<Result<bool>>;

public sealed class IsBrokerLaunchButtonEnabledQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<IsBrokerLaunchButtonEnabledQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsBrokerLaunchButtonEnabledQuery query, CancellationToken ct)
    {
        var enabled = await repository.IsLaunchButtonEnabledAsync(query.IdWebsite, ct);
        return Result.Success(enabled);
    }
}

// â”€â”€ Last publish date â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerLastPublishDateQuery(int IdWebsite) : IRequest<Result<DateTime?>>;

public sealed class GetBrokerLastPublishDateQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerLastPublishDateQuery, Result<DateTime?>>
{
    public async Task<Result<DateTime?>> Handle(GetBrokerLastPublishDateQuery query, CancellationToken ct)
    {
        var date = await repository.GetLastPublishDateAsync(query.IdWebsite, ct);
        return Result.Success(date);
    }
}

// â”€â”€ Launch info â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerLaunchInfoQuery(int IdWebsite) : IRequest<Result<BrokerLaunchInfo?>>;

public sealed class GetBrokerLaunchInfoQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerLaunchInfoQuery, Result<BrokerLaunchInfo?>>
{
    public async Task<Result<BrokerLaunchInfo?>> Handle(GetBrokerLaunchInfoQuery query, CancellationToken ct)
    {
        var info = await repository.GetLaunchInfoAsync(query.IdWebsite, ct);
        return Result.Success(info);
    }
}

// â”€â”€ Trial period â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerTrialPeriodQuery(int IdWebsite) : IRequest<Result<BrokerTrialPeriod?>>;

public sealed class GetBrokerTrialPeriodQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerTrialPeriodQuery, Result<BrokerTrialPeriod?>>
{
    public async Task<Result<BrokerTrialPeriod?>> Handle(GetBrokerTrialPeriodQuery query, CancellationToken ct)
    {
        var period = await repository.GetTrialPeriodAsync(query.IdWebsite, ct);
        return Result.Success(period);
    }
}

// â”€â”€ Footer text â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerFooterTextQuery(int IdWebsite)
    : IRequest<Result<string?>>, ICacheable
{
    public string CacheKey => $"broker-footer:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(15);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(3);
    public IReadOnlyList<string> Tags => [$"broker-footer:{IdWebsite}"];
}

public sealed class GetBrokerFooterTextQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerFooterTextQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetBrokerFooterTextQuery query, CancellationToken ct)
    {
        var text = await repository.GetFooterTextAsync(query.IdWebsite, ct);
        return Result.Success(text);
    }
}

// â”€â”€ Homepage templates â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerHomePageTemplatesQuery(int IdWebsite, int? IdCategory)
    : IRequest<Result<IReadOnlyList<HomePageTemplate>>>, ICacheable
{
    public string CacheKey => $"broker-hptemplates:{IdWebsite}:{IdCategory}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(15);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(2);
    public IReadOnlyList<string> Tags => [$"broker-hptemplates:{IdWebsite}"];
}

public sealed class GetBrokerHomePageTemplatesQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerHomePageTemplatesQuery, Result<IReadOnlyList<HomePageTemplate>>>
{
    public async Task<Result<IReadOnlyList<HomePageTemplate>>> Handle(GetBrokerHomePageTemplatesQuery query, CancellationToken ct)
    {
        var templates = await repository.GetHomePageTemplatesAsync(query.IdWebsite, query.IdCategory, ct);
        return Result.Success(templates);
    }
}

public sealed record GetBrokerHomePageTemplateByIdQuery(int IdWebsite, int IdTemplate)
    : IRequest<Result<HomePageTemplate?>>;

public sealed class GetBrokerHomePageTemplateByIdQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerHomePageTemplateByIdQuery, Result<HomePageTemplate?>>
{
    public async Task<Result<HomePageTemplate?>> Handle(GetBrokerHomePageTemplateByIdQuery query, CancellationToken ct)
    {
        var template = await repository.GetHomePageTemplateByIdAsync(query.IdWebsite, query.IdTemplate, ct);
        return Result.Success(template);
    }
}

// â”€â”€ Style guide â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerStyleGuideQuery(int IdWebsite)
    : IRequest<Result<string?>>, ICacheable
{
    public string CacheKey => $"broker-styleguide:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(30);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(5);
    public IReadOnlyList<string> Tags => [$"broker-styleguide:{IdWebsite}"];
}

public sealed class GetBrokerStyleGuideQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerStyleGuideQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetBrokerStyleGuideQuery query, CancellationToken ct)
    {
        var guide = await repository.GetStyleGuideAsync(query.IdWebsite, ct);
        return Result.Success(guide);
    }
}

// â”€â”€ Style section â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerStyleSectionQuery(int IdWebsite)
    : IRequest<Result<string?>>, ICacheable
{
    public string CacheKey => $"broker-stylesection:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(30);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(5);
    public IReadOnlyList<string> Tags => [$"broker-stylesection:{IdWebsite}"];
}

public sealed class GetBrokerStyleSectionQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<GetBrokerStyleSectionQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetBrokerStyleSectionQuery query, CancellationToken ct)
    {
        var section = await repository.GetStyleSectionAsync(query.IdWebsite, ct);
        return Result.Success(section);
    }
}

// â”€â”€ Setup completed â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record IsBrokerSetupCompletedQuery(int IdWebsite) : IRequest<Result<bool>>;

public sealed class IsBrokerSetupCompletedQueryHandler(IBrokerWebsiteRepository repository)
    : IRequestHandler<IsBrokerSetupCompletedQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(IsBrokerSetupCompletedQuery query, CancellationToken ct)
    {
        var completed = await repository.IsSetupCompletedAsync(query.IdWebsite, ct);
        return Result.Success(completed);
    }
}

