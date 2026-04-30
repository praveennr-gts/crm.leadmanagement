using Gabriels.CRM.Domain.Entities.Widgets;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Widgets;

public sealed record GetCustomWidgetsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<CustomWidget>>>;

internal sealed class GetCustomWidgetsHandler(IWidgetsRepository repo) : IRequestHandler<GetCustomWidgetsQuery, Result<IReadOnlyList<CustomWidget>>>
{
    public async Task<Result<IReadOnlyList<CustomWidget>>> Handle(GetCustomWidgetsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<CustomWidget>>.Success(await repo.GetConfigurationsAsync(req.IdWebsite, ct));
}

public sealed record GetCustomWidgetByIdQuery(int IdWidgetTemplate, int IdWebsite) : IRequest<Result<CustomWidgetTemplate?>>;

internal sealed class GetCustomWidgetByIdHandler(IWidgetsRepository repo) : IRequestHandler<GetCustomWidgetByIdQuery, Result<CustomWidgetTemplate?>>
{
    public async Task<Result<CustomWidgetTemplate?>> Handle(GetCustomWidgetByIdQuery req, CancellationToken ct)
        => Result<CustomWidgetTemplate?>.Success(await repo.GetByIdAsync(req.IdWidgetTemplate, req.IdWebsite, ct));
}
