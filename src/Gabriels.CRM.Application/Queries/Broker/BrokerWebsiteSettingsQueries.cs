using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Broker;

// â”€â”€ Get SEO â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerSeoQuery(int IdWebsite)
    : IRequest<Result<string?>>, ICacheable
{
    public string CacheKey => $"broker-seo:{IdWebsite}";
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(30);
    public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(5);
    public IReadOnlyList<string> Tags => [$"broker-seo:{IdWebsite}"];
}

public sealed class GetBrokerSeoQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetBrokerSeoQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetBrokerSeoQuery query, CancellationToken ct)
    {
        var seo = await repository.GetSeoAsync(query.IdWebsite, ct);
        return Result.Success(seo);
    }
}

// â”€â”€ Get Google Analytics â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetGoogleAnalyticsQuery(int IdWebsite) : IRequest<Result<string?>>;

public sealed class GetGoogleAnalyticsQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetGoogleAnalyticsQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetGoogleAnalyticsQuery query, CancellationToken ct)
    {
        var tagId = await repository.GetGoogleAnalyticsAsync(query.IdWebsite, ct);
        return Result.Success(tagId);
    }
}

// â”€â”€ Get Google Tag Manager â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetGoogleTagManagerQuery(int IdWebsite) : IRequest<Result<string?>>;

public sealed class GetGoogleTagManagerQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetGoogleTagManagerQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetGoogleTagManagerQuery query, CancellationToken ct)
    {
        var id = await repository.GetGoogleTagManagerAsync(query.IdWebsite, ct);
        return Result.Success(id);
    }
}

// â”€â”€ Get Google Maps â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetGoogleMapsQuery(int IdWebsite) : IRequest<Result<string?>>;

public sealed class GetGoogleMapsQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetGoogleMapsQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetGoogleMapsQuery query, CancellationToken ct)
    {
        var key = await repository.GetGoogleMapsAsync(query.IdWebsite, ct);
        return Result.Success(key);
    }
}

// â”€â”€ Get domain name â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerDomainNameQuery(int IdWebsite) : IRequest<Result<BrokerDomainStatus?>>;

public sealed class GetBrokerDomainNameQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetBrokerDomainNameQuery, Result<BrokerDomainStatus?>>
{
    public async Task<Result<BrokerDomainStatus?>> Handle(GetBrokerDomainNameQuery query, CancellationToken ct)
    {
        var domain = await repository.GetDomainNameAsync(query.IdWebsite, ct);
        return Result.Success(domain);
    }
}

// â”€â”€ Get domain status â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerDomainStatusQuery(int IdWebsite) : IRequest<Result<BrokerDomainStatus?>>;

public sealed class GetBrokerDomainStatusQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetBrokerDomainStatusQuery, Result<BrokerDomainStatus?>>
{
    public async Task<Result<BrokerDomainStatus?>> Handle(GetBrokerDomainStatusQuery query, CancellationToken ct)
    {
        var status = await repository.GetDomainStatusAsync(query.IdWebsite, ct);
        return Result.Success(status);
    }
}

// â”€â”€ Get SSL status â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerSslStatusQuery(int IdWebsite) : IRequest<Result<BrokerSslStatus?>>;

public sealed class GetBrokerSslStatusQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetBrokerSslStatusQuery, Result<BrokerSslStatus?>>
{
    public async Task<Result<BrokerSslStatus?>> Handle(GetBrokerSslStatusQuery query, CancellationToken ct)
    {
        var ssl = await repository.GetSslStatusAsync(query.IdWebsite, ct);
        return Result.Success(ssl);
    }
}

// â”€â”€ Get SSL ticket status â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record GetBrokerSslTicketStatusQuery(int IdWebsite) : IRequest<Result<BrokerSslStatus?>>;

public sealed class GetBrokerSslTicketStatusQueryHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<GetBrokerSslTicketStatusQuery, Result<BrokerSslStatus?>>
{
    public async Task<Result<BrokerSslStatus?>> Handle(GetBrokerSslTicketStatusQuery query, CancellationToken ct)
    {
        var status = await repository.GetSslTicketStatusAsync(query.IdWebsite, ct);
        return Result.Success(status);
    }
}

