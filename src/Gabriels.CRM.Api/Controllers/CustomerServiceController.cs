using Gabriels.CRM.Application.Queries.CustomerService;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/customer-service")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class CustomerServiceController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet("report-url")]
    public async Task<IActionResult> GetReportUrl(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomerServiceReportUrlQuery(currentUser.WebsiteId), ct);
        return Ok(new { url = result.Value ?? string.Empty });
    }

    [HttpGet("help/tooltips")]
    public async Task<IActionResult> GetAllTooltips(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllTooltipsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("help/tooltips/{key}")]
    public async Task<IActionResult> GetTooltip(string key, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTooltipQuery(key, currentUser.WebsiteId), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }
}

