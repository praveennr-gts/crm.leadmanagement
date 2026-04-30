using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.AgentWebsite;

public sealed record SaveNavigationCommand(string CurrentPages, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SaveNavigationHandler(INavigationRepository repo) : IRequestHandler<SaveNavigationCommand, Result>
{
    public async Task<Result> Handle(SaveNavigationCommand req, CancellationToken ct)
    {
        await repo.SaveNavigationAsync(req.CurrentPages, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SaveTestimonialCommand(JsonElement Testimonial, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class SaveTestimonialHandler(INavigationRepository repo) : IRequestHandler<SaveTestimonialCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveTestimonialCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.SaveTestimonialAsync(req.Testimonial.GetRawText(), req.IdAppUser, req.IdWebsite, ct));
}

public sealed record RemoveTestimonialCommand(int TestimonialId, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class RemoveTestimonialHandler(INavigationRepository repo) : IRequestHandler<RemoveTestimonialCommand, Result>
{
    public async Task<Result> Handle(RemoveTestimonialCommand req, CancellationToken ct)
    {
        await repo.RemoveTestimonialAsync(req.TestimonialId, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SavePressCommand(JsonElement Press, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class SavePressHandler(INavigationRepository repo) : IRequestHandler<SavePressCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SavePressCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.SavePressAsync(req.Press.GetRawText(), req.IdAppUser, req.IdWebsite, ct));
}

public sealed record RemovePressCommand(int PressId, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class RemovePressHandler(INavigationRepository repo) : IRequestHandler<RemovePressCommand, Result>
{
    public async Task<Result> Handle(RemovePressCommand req, CancellationToken ct)
    {
        await repo.RemovePressAsync(req.PressId, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SaveCustomPageCommand(JsonElement CustomPage, bool WithResponse, int IdAppUser, int IdWebsite) : IRequest<Result<int>>;

internal sealed class SaveCustomPageHandler(INavigationRepository repo) : IRequestHandler<SaveCustomPageCommand, Result<int>>
{
    public async Task<Result<int>> Handle(SaveCustomPageCommand req, CancellationToken ct)
        => Result<int>.Success(await repo.SaveCustomPageAsync(req.CustomPage.GetRawText(), req.WithResponse, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record SaveAllCustomPagesCommand(JsonElement CustomPages, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SaveAllCustomPagesHandler(INavigationRepository repo) : IRequestHandler<SaveAllCustomPagesCommand, Result>
{
    public async Task<Result> Handle(SaveAllCustomPagesCommand req, CancellationToken ct)
    {
        await repo.SaveAllCustomPagesAsync(req.CustomPages.GetRawText(), req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record RemoveCustomPageCommand(int PageId, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class RemoveCustomPageHandler(INavigationRepository repo) : IRequestHandler<RemoveCustomPageCommand, Result>
{
    public async Task<Result> Handle(RemoveCustomPageCommand req, CancellationToken ct)
    {
        await repo.RemoveCustomPageAsync(req.PageId, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record ActivateCustomPageCommand(int PageId, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class ActivateCustomPageHandler(INavigationRepository repo) : IRequestHandler<ActivateCustomPageCommand, Result>
{
    public async Task<Result> Handle(ActivateCustomPageCommand req, CancellationToken ct)
    {
        await repo.ActivateCustomPageAsync(req.PageId, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record DeactivateCustomPageCommand(int PageId, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class DeactivateCustomPageHandler(INavigationRepository repo) : IRequestHandler<DeactivateCustomPageCommand, Result>
{
    public async Task<Result> Handle(DeactivateCustomPageCommand req, CancellationToken ct)
    {
        await repo.DeactivateCustomPageAsync(req.PageId, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record SetCustomPageMetaCommand(int PageId, string Meta, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class SetCustomPageMetaHandler(INavigationRepository repo) : IRequestHandler<SetCustomPageMetaCommand, Result>
{
    public async Task<Result> Handle(SetCustomPageMetaCommand req, CancellationToken ct)
    {
        await repo.SetCustomPageMetaAsync(req.PageId, req.Meta, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}
