using Gabriels.CRM.Domain.Entities.Reports;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;

namespace Gabriels.CRM.Application.Queries.Reports;

public sealed record GetReportsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<Report>>>;

internal sealed class GetReportsHandler(IReportsRepository repo) : IRequestHandler<GetReportsQuery, Result<IReadOnlyList<Report>>>
{
    public async Task<Result<IReadOnlyList<Report>>> Handle(GetReportsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<Report>>.Success(await repo.GetAllAsync(req.IdWebsite, ct));
}

public sealed record GetReportDetailQuery(int IdReport, int IdWebsite) : IRequest<Result<(Report? Report, IReadOnlyList<ReportWidgetConfiguration> Widgets)>>;

internal sealed class GetReportDetailHandler(IReportsRepository repo) : IRequestHandler<GetReportDetailQuery, Result<(Report?, IReadOnlyList<ReportWidgetConfiguration>)>>
{
    public async Task<Result<(Report?, IReadOnlyList<ReportWidgetConfiguration>)>> Handle(GetReportDetailQuery req, CancellationToken ct)
    {
        var report = await repo.GetByIdAsync(req.IdReport, req.IdWebsite, ct);
        var widgets = await repo.GetWidgetConfigurationsAsync(req.IdReport, ct);
        return Result<(Report?, IReadOnlyList<ReportWidgetConfiguration>)>.Success((report, widgets));
    }
}

public sealed record GetWidgetsConfigurationsQuery(int IdWebsite) : IRequest<Result<IReadOnlyList<ReportWidgetConfiguration>>>;

internal sealed class GetWidgetsConfigurationsHandler(IReportsRepository repo) : IRequestHandler<GetWidgetsConfigurationsQuery, Result<IReadOnlyList<ReportWidgetConfiguration>>>
{
    public async Task<Result<IReadOnlyList<ReportWidgetConfiguration>>> Handle(GetWidgetsConfigurationsQuery req, CancellationToken ct)
        => Result<IReadOnlyList<ReportWidgetConfiguration>>.Success(await repo.GetAllWidgetConfigurationsAsync(req.IdWebsite, ct));
}

public sealed record GetWidgetDataQuery(int IdWidget, string? ParamsJson, int IdWebsite) : IRequest<Result<WidgetData>>;

internal sealed class GetWidgetDataHandler(IReportsRepository repo) : IRequestHandler<GetWidgetDataQuery, Result<WidgetData>>
{
    public async Task<Result<WidgetData>> Handle(GetWidgetDataQuery req, CancellationToken ct)
        => Result<WidgetData>.Success(await repo.GetWidgetDataAsync(req.IdWidget, req.ParamsJson, req.IdWebsite, ct));
}
