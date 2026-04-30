using System.Text.Json;
using Gabriels.CRM.Application.Behaviors;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Commands.Broker;

// â”€â”€ Set SEO â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetBrokerSeoCommand(int IdWebsite, JsonElement Seo)
    : IRequest<Result>, ICacheInvalidator
{
    public IReadOnlyList<string> InvalidationTags => [$"broker-seo:{IdWebsite}"];
}

public sealed class SetBrokerSeoCommandHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<SetBrokerSeoCommand, Result>
{
    public async Task<Result> Handle(SetBrokerSeoCommand cmd, CancellationToken ct)
    {
        await repository.SetSeoAsync(cmd.IdWebsite, cmd.Seo.GetRawText(), ct);
        return Result.Success();
    }
}

// â”€â”€ Set Google Analytics â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetGoogleAnalyticsCommand(int IdWebsite, string? GoogleAnalyticsTagId) : IRequest<Result>;

public sealed class SetGoogleAnalyticsCommandHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<SetGoogleAnalyticsCommand, Result>
{
    public async Task<Result> Handle(SetGoogleAnalyticsCommand cmd, CancellationToken ct)
    {
        await repository.SetGoogleAnalyticsAsync(cmd.IdWebsite, cmd.GoogleAnalyticsTagId, ct);
        return Result.Success();
    }
}

// â”€â”€ Set Google Tag Manager â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetGoogleTagManagerCommand(int IdWebsite, string? GoogleTagManagerId) : IRequest<Result>;

public sealed class SetGoogleTagManagerCommandHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<SetGoogleTagManagerCommand, Result>
{
    public async Task<Result> Handle(SetGoogleTagManagerCommand cmd, CancellationToken ct)
    {
        await repository.SetGoogleTagManagerAsync(cmd.IdWebsite, cmd.GoogleTagManagerId, ct);
        return Result.Success();
    }
}

// â”€â”€ Set Google Maps â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetGoogleMapsCommand(int IdWebsite, string? GoogleMapsApiKey) : IRequest<Result>;

public sealed class SetGoogleMapsCommandHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<SetGoogleMapsCommand, Result>
{
    public async Task<Result> Handle(SetGoogleMapsCommand cmd, CancellationToken ct)
    {
        await repository.SetGoogleMapsAsync(cmd.IdWebsite, cmd.GoogleMapsApiKey, ct);
        return Result.Success();
    }
}

// â”€â”€ Set domain name â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetBrokerDomainNameCommand(int IdWebsite, string DomainName) : IRequest<Result>;

public sealed class SetBrokerDomainNameCommandHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<SetBrokerDomainNameCommand, Result>
{
    public async Task<Result> Handle(SetBrokerDomainNameCommand cmd, CancellationToken ct)
    {
        await repository.SetDomainNameAsync(cmd.IdWebsite, cmd.DomainName, ct);
        return Result.Success();
    }
}

// â”€â”€ Set SSL certificate â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetBrokerSslCertificateCommand(int IdWebsite, bool IsSslAdded) : IRequest<Result>;

public sealed class SetBrokerSslCertificateCommandHandler(IBrokerWebsiteSettingsRepository repository)
    : IRequestHandler<SetBrokerSslCertificateCommand, Result>
{
    public async Task<Result> Handle(SetBrokerSslCertificateCommand cmd, CancellationToken ct)
    {
        await repository.SetSslCertificateAsync(cmd.IdWebsite, cmd.IsSslAdded, ct);
        return Result.Success();
    }
}

