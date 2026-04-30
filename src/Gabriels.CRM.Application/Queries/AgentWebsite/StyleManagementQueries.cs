using Gabriels.CRM.Domain.Entities.AgentWebsite;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.AgentWebsite;

public sealed record GetCustomColorOptionsQuery(int? IdCollection, int? IdHeaderStyle, bool? IsTopPick, int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<ColorOption>>>;

internal sealed class GetCustomColorOptionsHandler(IStyleManagementRepository repo) : IRequestHandler<GetCustomColorOptionsQuery, Result<IReadOnlyList<ColorOption>>>
{
    public async Task<Result<IReadOnlyList<ColorOption>>> Handle(GetCustomColorOptionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ColorOption>>.Success(await repo.GetCustomColorsAsync(req.IdCollection, req.IdHeaderStyle, req.IsTopPick, req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetFontsQuery(int IdAppUser, int IdWebsite) : IRequest<Result<IReadOnlyList<FontOption>>>;

internal sealed class GetFontsHandler(IStyleManagementRepository repo) : IRequestHandler<GetFontsQuery, Result<IReadOnlyList<FontOption>>>
{
    public async Task<Result<IReadOnlyList<FontOption>>> Handle(GetFontsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<FontOption>>.Success(await repo.GetFontsAsync(req.IdAppUser, req.IdWebsite, ct));
}

public sealed record GetColorCollectionsQuery(int? IdCollection, int IdWebsite) : IRequest<Result<IReadOnlyList<ColorCollection>>>;

internal sealed class GetColorCollectionsHandler(IStyleManagementRepository repo) : IRequestHandler<GetColorCollectionsQuery, Result<IReadOnlyList<ColorCollection>>>
{
    public async Task<Result<IReadOnlyList<ColorCollection>>> Handle(GetColorCollectionsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ColorCollection>>.Success(await repo.GetColorCollectionsAsync(req.IdCollection, req.IdWebsite, ct));
}

public sealed record GetColorHeaderStylesQuery(int? IdCollection, int? IdHeaderStyle, int IdWebsite) : IRequest<Result<IReadOnlyList<HeaderStyle>>>;

internal sealed class GetColorHeaderStylesHandler(IStyleManagementRepository repo) : IRequestHandler<GetColorHeaderStylesQuery, Result<IReadOnlyList<HeaderStyle>>>
{
    public async Task<Result<IReadOnlyList<HeaderStyle>>> Handle(GetColorHeaderStylesQuery req, CancellationToken ct)
        => Result<IReadOnlyList<HeaderStyle>>.Success(await repo.GetColorHeaderStylesAsync(req.IdCollection, req.IdHeaderStyle, req.IdWebsite, ct));
}
