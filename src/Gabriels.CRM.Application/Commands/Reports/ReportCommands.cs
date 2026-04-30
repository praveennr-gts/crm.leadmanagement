using Gabriels.CRM.Domain.Entities.Reports;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Results;
using MediatR;
using System.Text;
using System.Text.Json;

namespace Gabriels.CRM.Application.Commands.Reports;

public sealed record RunReportCommand(int IdReport, JsonElement? Filters, int PageSize, int Page, int IdWebsite) : IRequest<Result<ReportResult>>;

internal sealed class RunReportHandler(IReportsRepository repo) : IRequestHandler<RunReportCommand, Result<ReportResult>>
{
    public async Task<Result<ReportResult>> Handle(RunReportCommand req, CancellationToken ct)
    {
        var filtersJson = req.Filters?.GetRawText();
        var result = await repo.RunReportAsync(req.IdReport, filtersJson, req.PageSize, req.Page, req.IdWebsite, ct);
        return Result<ReportResult>.Success(result);
    }
}

public sealed record RunReportActionCommand(int IdReport, string ActionName, JsonElement? Parameters, int IdWebsite) : IRequest<Result>;

internal sealed class RunReportActionHandler(IReportsRepository repo) : IRequestHandler<RunReportActionCommand, Result>
{
    public async Task<Result> Handle(RunReportActionCommand req, CancellationToken ct)
    {
        await repo.RunReportActionAsync(req.IdReport, req.ActionName, req.Parameters?.GetRawText(), req.IdWebsite, ct);
        return Result.Success();
    }
}

public sealed record ExportReportCsvCommand(int IdReport, JsonElement? Filters, int PageSize, int Page, int IdWebsite) : IRequest<Result<byte[]>>;

internal sealed class ExportReportCsvHandler(IReportsRepository repo) : IRequestHandler<ExportReportCsvCommand, Result<byte[]>>
{
    public async Task<Result<byte[]>> Handle(ExportReportCsvCommand req, CancellationToken ct)
    {
        var filtersJson = req.Filters?.GetRawText();
        var reportResult = await repo.RunReportAsync(req.IdReport, filtersJson, int.MaxValue, 1, req.IdWebsite, ct);
        var csv = Encoding.UTF8.GetBytes(reportResult.DataJson ?? string.Empty);
        return Result<byte[]>.Success(csv);
    }
}

public sealed record LogTemplateEventCommand(int IdTemplate, string EventType, int? IdContact, int IdAppUser, int IdWebsite) : IRequest<Result>;

internal sealed class LogTemplateEventHandler(IReportsRepository repo) : IRequestHandler<LogTemplateEventCommand, Result>
{
    public async Task<Result> Handle(LogTemplateEventCommand req, CancellationToken ct)
    {
        await repo.LogTemplateEventAsync(req.IdTemplate, req.EventType, req.IdContact, req.IdAppUser, req.IdWebsite, ct);
        return Result.Success();
    }
}
