using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.AgentWebsite;

public sealed record GetNavigationQuery(int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<NavigationPage>>>;

internal sealed class GetNavigationHandler(INavigationRepository repo) : IRequestHandler<GetNavigationQuery, Result<IReadOnlyList<NavigationPage>>>
{
    public async Task<Result<IReadOnlyList<NavigationPage>>> Handle(GetNavigationQuery req, CancellationToken ct)
        => Result<IReadOnlyList<NavigationPage>>.Success(await repo.GetNavigationAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetTestimonialsQuery(int? TestimonialId, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<Testimonial>>>;

internal sealed class GetTestimonialsHandler(INavigationRepository repo) : IRequestHandler<GetTestimonialsQuery, Result<IReadOnlyList<Testimonial>>>
{
    public async Task<Result<IReadOnlyList<Testimonial>>> Handle(GetTestimonialsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Testimonial>>.Success(await repo.GetTestimonialsAsync(req.TestimonialId, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetPressQuery(int? PressId, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<PressItem>>>;

internal sealed class GetPressHandler(INavigationRepository repo) : IRequestHandler<GetPressQuery, Result<IReadOnlyList<PressItem>>>
{
    public async Task<Result<IReadOnlyList<PressItem>>> Handle(GetPressQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PressItem>>.Success(await repo.GetPressAsync(req.PressId, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetCustomPagesQuery(int? PageId, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<CustomPage>>>;

internal sealed class GetCustomPagesHandler(INavigationRepository repo) : IRequestHandler<GetCustomPagesQuery, Result<IReadOnlyList<CustomPage>>>
{
    public async Task<Result<IReadOnlyList<CustomPage>>> Handle(GetCustomPagesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CustomPage>>.Success(await repo.GetCustomPagesAsync(req.PageId, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetLibrarySourcesQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<LibrarySource>>>;

internal sealed class GetLibrarySourcesHandler(INavigationRepository repo) : IRequestHandler<GetLibrarySourcesQuery, Result<IReadOnlyList<LibrarySource>>>
{
    public async Task<Result<IReadOnlyList<LibrarySource>>> Handle(GetLibrarySourcesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<LibrarySource>>.Success(await repo.GetLibrarySourcesAsync(req.IdWebsite, ct));
}

public sealed record GetCustomPageMetaQuery(int PageId, int IdWebsite) : IRequest<Result<PageMeta?>>;

internal sealed class GetCustomPageMetaHandler(INavigationRepository repo) : IRequestHandler<GetCustomPageMetaQuery, Result<PageMeta?>>
{
    public async Task<Result<PageMeta?>> Handle(GetCustomPageMetaQuery req, CancellationToken ct)
        => Result<PageMeta?>.Success(await repo.GetCustomPageMetaAsync(req.PageId, req.IdWebsite, ct));
}
