using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.AgentWebsite;

public sealed record ActivateSlidesCommand(JsonElement Activation, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class ActivateSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<ActivateSlidesCommand, Result>
{
    public async Task<Result> Handle(ActivateSlidesCommand req, CancellationToken ct)
    {
        await repo.ActivateSlidesAsync(req.Activation.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record DeactivateSlidesCommand(JsonElement Activation, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class DeactivateSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<DeactivateSlidesCommand, Result>
{
    public async Task<Result> Handle(DeactivateSlidesCommand req, CancellationToken ct)
    {
        await repo.DeactivateSlidesAsync(req.Activation.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record ReorderSlidesCommand(int Id, int Index, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class ReorderSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<ReorderSlidesCommand, Result>
{
    public async Task<Result> Handle(ReorderSlidesCommand req, CancellationToken ct)
    {
        await repo.ReorderSlidesAsync(req.Id, req.Index, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record DeleteSlideCommand(int Id, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class DeleteSlideHandler(IMediaCarouselRepository repo) : IRequestHandler<DeleteSlideCommand, Result>
{
    public async Task<Result> Handle(DeleteSlideCommand req, CancellationToken ct)
    {
        await repo.DeleteSlideAsync(req.Id, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetSlideSettingsCommand(int Id, JsonElement Settings, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetSlideSettingsHandler(IMediaCarouselRepository repo) : IRequestHandler<SetSlideSettingsCommand, Result>
{
    public async Task<Result> Handle(SetSlideSettingsCommand req, CancellationToken ct)
    {
        await repo.SetSlideSettingsAsync(req.Id, req.Settings.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetImageSlideSettingsCommand(int Id, JsonElement Settings, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetImageSlideSettingsHandler(IMediaCarouselRepository repo) : IRequestHandler<SetImageSlideSettingsCommand, Result>
{
    public async Task<Result> Handle(SetImageSlideSettingsCommand req, CancellationToken ct)
    {
        await repo.SetImageSlideSettingsAsync(req.Id, req.Settings.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetVideoSlideSettingsCommand(int Id, JsonElement Settings, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetVideoSlideSettingsHandler(IMediaCarouselRepository repo) : IRequestHandler<SetVideoSlideSettingsCommand, Result>
{
    public async Task<Result> Handle(SetVideoSlideSettingsCommand req, CancellationToken ct)
    {
        await repo.SetVideoSlideSettingsAsync(req.Id, req.Settings.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record ActivateBrokerSlidesCommand(JsonElement Activation, int IdWebsite) : IRequest<Result>;

internal sealed class ActivateBrokerSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<ActivateBrokerSlidesCommand, Result>
{
    public async Task<Result> Handle(ActivateBrokerSlidesCommand req, CancellationToken ct)
    {
        await repo.ActivateBrokerSlidesAsync(req.Activation.GetRawText(), req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record DeactivateBrokerSlidesCommand(JsonElement Activation, int IdWebsite) : IRequest<Result>;

internal sealed class DeactivateBrokerSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<DeactivateBrokerSlidesCommand, Result>
{
    public async Task<Result> Handle(DeactivateBrokerSlidesCommand req, CancellationToken ct)
    {
        await repo.DeactivateBrokerSlidesAsync(req.Activation.GetRawText(), req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetDisplayOptionCommand(JsonElement Display, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetDisplayOptionHandler(IMediaCarouselRepository repo) : IRequestHandler<SetDisplayOptionCommand, Result>
{
    public async Task<Result> Handle(SetDisplayOptionCommand req, CancellationToken ct)
    {
        await repo.SetDisplayOptionAsync(req.Display.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetAutoActivateCommand(bool AutoActivate, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetAutoActivateHandler(IMediaCarouselRepository repo) : IRequestHandler<SetAutoActivateCommand, Result>
{
    public async Task<Result> Handle(SetAutoActivateCommand req, CancellationToken ct)
    {
        await repo.SetAutoActivateAsync(req.AutoActivate, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record EnableAutoActivateCommand(int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class EnableAutoActivateHandler(IMediaCarouselRepository repo) : IRequestHandler<EnableAutoActivateCommand, Result>
{
    public async Task<Result> Handle(EnableAutoActivateCommand req, CancellationToken ct)
    {
        await repo.EnableAutoActivateAsync(req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record DisableAutoActivateCommand(int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class DisableAutoActivateHandler(IMediaCarouselRepository repo) : IRequestHandler<DisableAutoActivateCommand, Result>
{
    public async Task<Result> Handle(DisableAutoActivateCommand req, CancellationToken ct)
    {
        await repo.DisableAutoActivateAsync(req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetHasNewListingsBeenAddedCommand(bool HasNewListingsBeenAdded, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetHasNewListingsBeenAddedHandler(IMediaCarouselRepository repo) : IRequestHandler<SetHasNewListingsBeenAddedCommand, Result>
{
    public async Task<Result> Handle(SetHasNewListingsBeenAddedCommand req, CancellationToken ct)
    {
        await repo.SetHasNewListingsAddedAsync(req.HasNewListingsBeenAdded, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record CheckNewFeedListingsCommand(int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class CheckNewFeedListingsHandler(IMediaCarouselRepository repo) : IRequestHandler<CheckNewFeedListingsCommand, Result>
{
    public async Task<Result> Handle(CheckNewFeedListingsCommand req, CancellationToken ct)
    {
        await repo.CheckNewFeedListingsAsync(req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}
