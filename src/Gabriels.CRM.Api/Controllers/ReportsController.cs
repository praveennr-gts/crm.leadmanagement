using Gabriels.CRM.Application.Commands.Reports;
using Gabriels.CRM.Application.Queries.Reports;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/reports")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ReportsController(IMediator mediator, ICurrentUserProvider currentUser, ILogger<ReportsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetReportsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idReport:int}")]
    public async Task<IActionResult> GetById(int idReport, CancellationToken ct)
    {
        var result = await mediator.Send(new GetReportDetailQuery(idReport, currentUser.WebsiteId), ct);
        return Ok(new { report = result.Value.Report, widgets = result.Value.Widgets });
    }

    [HttpPost("{idReport:int}/run")]
    public async Task<IActionResult> RunReport(int idReport, [FromBody] RunReportRequest request, CancellationToken ct)
    {
        logger.LogInformation("Report {Id} run by {User}", idReport, User.Identity?.Name);
        var result = await mediator.Send(new RunReportCommand(
            idReport, request.Filters, request.PageSize ?? 50, request.Page ?? 1, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idReport:int}/run-action")]
    public async Task<IActionResult> RunReportAction(int idReport, [FromBody] RunReportActionRequest request, CancellationToken ct)
    {
        await mediator.Send(new RunReportActionCommand(idReport, request.ActionName, request.Parameters, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("widgets")]
    public async Task<IActionResult> GetWidgetsConfigurations(CancellationToken ct)
    {
        var result = await mediator.Send(new GetWidgetsConfigurationsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("widgets/{idWidget:int}/data")]
    public async Task<IActionResult> GetWidgetData(int idWidget, [FromBody] JsonElement widgetParams, CancellationToken ct)
    {
        var result = await mediator.Send(new GetWidgetDataQuery(idWidget, widgetParams.GetRawText(), currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("{idReport:int}/csv")]
    public async Task<IActionResult> ExportCsv(int idReport, [FromBody] RunReportRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ExportReportCsvCommand(
            idReport, request.Filters, request.PageSize ?? int.MaxValue, request.Page ?? 1, currentUser.WebsiteId), ct);
        return File(result.Value, "text/csv", $"report-{idReport}.csv");
    }

    [HttpPost("log-template-event")]
    public async Task<IActionResult> LogTemplateEvent([FromBody] LogTemplateEventRequest request, CancellationToken ct)
    {
        await mediator.Send(new LogTemplateEventCommand(
            request.IdTemplate, request.EventType, request.IdContact, currentUser.UserId, currentUser.WebsiteId), ct);
        return NoContent();
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record RunReportRequest(JsonElement? Filters, int? PageSize, int? Page);
public sealed record RunReportActionRequest(string ActionName, JsonElement? Parameters);
public sealed record LogTemplateEventRequest(int IdTemplate, string EventType, int? IdContact);

