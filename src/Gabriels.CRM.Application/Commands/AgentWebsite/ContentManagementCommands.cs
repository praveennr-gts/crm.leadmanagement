using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.AgentWebsite;

public sealed record SetContentSectionsCommand(JsonElement Sections, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetContentSectionsHandler(IContentManagementRepository repo) : IRequestHandler<SetContentSectionsCommand, Result>
{
    public async Task<Result> Handle(SetContentSectionsCommand req, CancellationToken ct)
    {
        await repo.SetSectionsAsync(req.Sections.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetContentSectionStatusCommand(int Id, bool Active, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetContentSectionStatusHandler(IContentManagementRepository repo) : IRequestHandler<SetContentSectionStatusCommand, Result>
{
    public async Task<Result> Handle(SetContentSectionStatusCommand req, CancellationToken ct)
    {
        await repo.SetSectionStatusAsync(req.Id, req.Active, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetContentCustomTilesCommand(JsonElement Tiles, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetContentCustomTilesHandler(IContentManagementRepository repo) : IRequestHandler<SetContentCustomTilesCommand, Result>
{
    public async Task<Result> Handle(SetContentCustomTilesCommand req, CancellationToken ct)
    {
        await repo.SetCustomTilesAsync(req.Tiles.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record ReorderTilesCommand(int Id, int Index, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class ReorderTilesHandler(IContentManagementRepository repo) : IRequestHandler<ReorderTilesCommand, Result>
{
    public async Task<Result> Handle(ReorderTilesCommand req, CancellationToken ct)
    {
        await repo.ReorderTilesAsync(req.Id, req.Index, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetContentPropertyWidgetsCommand(JsonElement Widgets, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetContentPropertyWidgetsHandler(IContentManagementRepository repo) : IRequestHandler<SetContentPropertyWidgetsCommand, Result>
{
    public async Task<Result> Handle(SetContentPropertyWidgetsCommand req, CancellationToken ct)
    {
        await repo.SetPropertyWidgetsAsync(req.Widgets.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetCustomContentCommand(JsonElement CustomContent, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetCustomContentHandler(IContentManagementRepository repo) : IRequestHandler<SetCustomContentCommand, Result>
{
    public async Task<Result> Handle(SetCustomContentCommand req, CancellationToken ct)
    {
        await repo.SetCustomContentAsync(req.CustomContent.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetCustomContentStatusCommand(JsonElement CustomContent, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetCustomContentStatusHandler(IContentManagementRepository repo) : IRequestHandler<SetCustomContentStatusCommand, Result>
{
    public async Task<Result> Handle(SetCustomContentStatusCommand req, CancellationToken ct)
    {
        await repo.SetCustomContentStatusAsync(req.CustomContent.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetAboutUsCommand(string? Title, string? Text, string? BackgroundImageUrl, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetAboutUsHandler(IContentManagementRepository repo) : IRequestHandler<SetAboutUsCommand, Result>
{
    public async Task<Result> Handle(SetAboutUsCommand req, CancellationToken ct)
    {
        await repo.SetAboutUsAsync(req.Title, req.Text, req.BackgroundImageUrl, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}
