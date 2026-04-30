using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.AgentWebsite;

public sealed record GetAgentSlidesQuery(string? Type, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<AgentSlide>>>;

internal sealed class GetAgentSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<GetAgentSlidesQuery, Result<IReadOnlyList<AgentSlide>>>
{
    public async Task<Result<IReadOnlyList<AgentSlide>>> Handle(GetAgentSlidesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AgentSlide>>.Success(await repo.GetAgentSlidesAsync(req.Type, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetSlideSettingsQuery(int Id, string? IdListing, int IdAppUser, int IdWebsite) : IRequest<Result<string?>>;

internal sealed class GetSlideSettingsHandler(IMediaCarouselRepository repo) : IRequestHandler<GetSlideSettingsQuery, Result<string?>>
{
    public async Task<Result<string?>> Handle(GetSlideSettingsQuery req, CancellationToken ct)
        => Result<string?>.Success(await repo.GetSlideSettingsAsync(req.Id, req.IdListing, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetBrokerSlidesQuery(string? Type, int IdWebsite) : IRequest<Result<IReadOnlyList<AgentSlide>>>;

internal sealed class GetBrokerSlidesHandler(IMediaCarouselRepository repo) : IRequestHandler<GetBrokerSlidesQuery, Result<IReadOnlyList<AgentSlide>>>
{
    public async Task<Result<IReadOnlyList<AgentSlide>>> Handle(GetBrokerSlidesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<AgentSlide>>.Success(await repo.GetBrokerSlidesAsync(req.Type, req.IdWebsite, ct));
}

public sealed record GetDisplayOptionQuery(int IdAppUser, int IdWebsite) : IRequest<Result<CarouselDisplayOption?>>;

internal sealed class GetDisplayOptionHandler(IMediaCarouselRepository repo) : IRequestHandler<GetDisplayOptionQuery, Result<CarouselDisplayOption?>>
{
    public async Task<Result<CarouselDisplayOption?>> Handle(GetDisplayOptionQuery req, CancellationToken ct)
        => Result<CarouselDisplayOption?>.Success(await repo.GetDisplayOptionAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetAutoActivateQuery(int IdAppUser, int IdWebsite) : IRequest<Result<AutoActivateSetting?>>;

internal sealed class GetAutoActivateHandler(IMediaCarouselRepository repo) : IRequestHandler<GetAutoActivateQuery, Result<AutoActivateSetting?>>
{
    public async Task<Result<AutoActivateSetting?>> Handle(GetAutoActivateQuery req, CancellationToken ct)
        => Result<AutoActivateSetting?>.Success(await repo.GetAutoActivateAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetHasNewListingsBeenAddedQuery(int IdAppUser, int IdWebsite) : IRequest<Result<bool>>;

internal sealed class GetHasNewListingsBeenAddedHandler(IMediaCarouselRepository repo) : IRequestHandler<GetHasNewListingsBeenAddedQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(GetHasNewListingsBeenAddedQuery req, CancellationToken ct)
        => Result<bool>.Success(await repo.GetHasNewListingsAddedAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetVideoLocationsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<VideoLocation>>>;

internal sealed class GetVideoLocationsHandler(IMediaCarouselRepository repo) : IRequestHandler<GetVideoLocationsQuery, Result<IReadOnlyList<VideoLocation>>>
{
    public async Task<Result<IReadOnlyList<VideoLocation>>> Handle(GetVideoLocationsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<VideoLocation>>.Success(await repo.GetVideoLocationsAsync(req.IdWebsite, ct));
}

public sealed record GetVideosByLocationQuery(int? IdRegion, int IdWebsite) : IRequest<Result<IReadOnlyList<CarouselVideo>>>;

internal sealed class GetVideosByLocationHandler(IMediaCarouselRepository repo) : IRequestHandler<GetVideosByLocationQuery, Result<IReadOnlyList<CarouselVideo>>>
{
    public async Task<Result<IReadOnlyList<CarouselVideo>>> Handle(GetVideosByLocationQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CarouselVideo>>.Success(await repo.GetVideosByLocationAsync(req.IdRegion, req.IdWebsite, ct));
}
