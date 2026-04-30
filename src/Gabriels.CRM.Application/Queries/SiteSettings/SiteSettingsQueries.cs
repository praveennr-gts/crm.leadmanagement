using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.SiteSettings;

public sealed record GetSiteSettingsQuery(int IdAppUser, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetSiteSettingsHandler(ISiteSettingsRepository repo) : IRequestHandler<GetSiteSettingsQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetSiteSettingsQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetContextSettingsQuery(int IdAppUser, int IdWebsite, int IdContext) : IRequest<Result<string?>>;

internal sealed class GetContextSettingsHandler(ISiteSettingsRepository repo) : IRequestHandler<GetContextSettingsQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetContextSettingsQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetContextSettingsAsync(req.IdAppUser, req.IdWebsite, req.IdContext, ct));
}

public sealed record GetNotificationPreferencesQuery(int IdAppUser, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetNotificationPreferencesHandler(ISiteSettingsRepository repo) : IRequestHandler<GetNotificationPreferencesQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetNotificationPreferencesQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetNotificationPreferencesAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetQuickLinksQuery(int IdAppUser, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetQuickLinksHandler(ISiteSettingsRepository repo) : IRequestHandler<GetQuickLinksQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetQuickLinksQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetQuickLinksAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetUserConfigurationQuery(int IdAppUser, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetUserConfigurationHandler(ISiteSettingsRepository repo) : IRequestHandler<GetUserConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetUserConfigurationQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetUserConfigurationAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetDefaultConfigurationQuery(int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetDefaultConfigurationHandler(ISiteSettingsRepository repo) : IRequestHandler<GetDefaultConfigurationQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetDefaultConfigurationQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetDefaultConfigurationAsync(req.IdWebsite, ct));
}
