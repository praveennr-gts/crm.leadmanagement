using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.AgentWebsite;

public sealed record GetContentSectionsQuery(int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<ContentSection>>>;

internal sealed class GetContentSectionsHandler(IContentManagementRepository repo) : IRequestHandler<GetContentSectionsQuery, Result<IReadOnlyList<ContentSection>>>
{
    public async Task<Result<IReadOnlyList<ContentSection>>> Handle(GetContentSectionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ContentSection>>.Success(await repo.GetSectionsAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetContentCustomTilesQuery(int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<CustomTile>>>;

internal sealed class GetContentCustomTilesHandler(IContentManagementRepository repo) : IRequestHandler<GetContentCustomTilesQuery, Result<IReadOnlyList<CustomTile>>>
{
    public async Task<Result<IReadOnlyList<CustomTile>>> Handle(GetContentCustomTilesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CustomTile>>.Success(await repo.GetCustomTilesAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetContentPropertyWidgetsQuery(int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<PropertyWidget>>>;

internal sealed class GetContentPropertyWidgetsHandler(IContentManagementRepository repo) : IRequestHandler<GetContentPropertyWidgetsQuery, Result<IReadOnlyList<PropertyWidget>>>
{
    public async Task<Result<IReadOnlyList<PropertyWidget>>> Handle(GetContentPropertyWidgetsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<PropertyWidget>>.Success(await repo.GetPropertyWidgetsAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetCustomContentQuery(int? ContentId, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<CustomContent>>>;

internal sealed class GetCustomContentHandler(IContentManagementRepository repo) : IRequestHandler<GetCustomContentQuery, Result<IReadOnlyList<CustomContent>>>
{
    public async Task<Result<IReadOnlyList<CustomContent>>> Handle(GetCustomContentQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CustomContent>>.Success(await repo.GetCustomContentAsync(req.ContentId, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetAboutUsQuery(int IdAppUser, int IdWebsite) : IRequest<Result<AboutUs?>>;

internal sealed class GetAboutUsHandler(IContentManagementRepository repo) : IRequestHandler<GetAboutUsQuery, Result<AboutUs?>>
{
    public async Task<Result<AboutUs?>> Handle(GetAboutUsQuery req, CancellationToken ct)
        => Result<AboutUs?>.Success(await repo.GetAboutUsAsync(req.IdAppUser, req.IdWebsite, ct));
}
