using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.SiteSettings;

public sealed record UpdateSiteSettingsCommand(int IdAppUser, int IdWebsite, JsonElement Settings) : IRequest<Result>;

internal sealed class UpdateSiteSettingsHandler(ISiteSettingsRepository repo) : IRequestHandler<UpdateSiteSettingsCommand, Result>
{
    public async Task<Result> Handle(UpdateSiteSettingsCommand req, CancellationToken ct)
    {
        await repo.UpdateAsync(req.IdAppUser, req.IdWebsite, req.Settings.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record UpdateContextSettingsCommand(int IdAppUser, int IdWebsite, int IdContext, JsonElement Settings) : IRequest<Result>;

internal sealed class UpdateContextSettingsHandler(ISiteSettingsRepository repo) : IRequestHandler<UpdateContextSettingsCommand, Result>
{
    public async Task<Result> Handle(UpdateContextSettingsCommand req, CancellationToken ct)
    {
        await repo.UpdateContextSettingsAsync(req.IdAppUser, req.IdWebsite, req.IdContext, req.Settings.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record UpdateNotificationPreferencesCommand(int IdAppUser, int IdWebsite, JsonElement Preferences) : IRequest<Result>;

internal sealed class UpdateNotificationPreferencesHandler(ISiteSettingsRepository repo) : IRequestHandler<UpdateNotificationPreferencesCommand, Result>
{
    public async Task<Result> Handle(UpdateNotificationPreferencesCommand req, CancellationToken ct)
    {
        await repo.UpdateNotificationPreferencesAsync(req.IdAppUser, req.IdWebsite, req.Preferences.GetRawText(), ct);
        return Result.Success();
    }
}

public sealed record UpdateQuickLinksCommand(int IdAppUser, int IdWebsite, JsonElement QuickLinks) : IRequest<Result>;

internal sealed class UpdateQuickLinksHandler(ISiteSettingsRepository repo) : IRequestHandler<UpdateQuickLinksCommand, Result>
{
    public async Task<Result> Handle(UpdateQuickLinksCommand req, CancellationToken ct)
    {
        await repo.UpdateQuickLinksAsync(req.IdAppUser, req.IdWebsite, req.QuickLinks.GetRawText(), ct);
        return Result.Success();
    }
}
