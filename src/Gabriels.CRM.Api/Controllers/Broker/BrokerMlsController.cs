using Gabriels.CRM.Application.Commands.Broker;
using Gabriels.CRM.Application.Queries.Broker;
using Gabriels.CRM.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Gabriels.CRM.Shared.Options;

namespace Gabriels.CRM.Api.Controllers.Broker;

[ApiController]
[Route("api/v{version:apiVersion}/broker/mls")]
[Authorize(Roles = "Broker,Admin")]
[EnableRateLimiting("per-user")]
public sealed class BrokerMlsController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    IOptions<AdminApiOptions> adminApiOpts,
    ILogger<BrokerMlsController> logger) : ControllerBase
{
    // â”€â”€ MLS boards â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost]
    public async Task<IActionResult> AddMls([FromBody] AddMlsRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} adding MLS {IdMls}", User.Identity?.Name, request.IdMls);
        await mediator.Send(new AddMlsCommand(
            currentUser.WebsiteId, request.IdMls, request.MlsName, request.IsNewMls), ct);
        return Ok();
    }

    [HttpDelete("{idMls:int}")]
    public async Task<IActionResult> DeleteMls(int idMls, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} deleting MLS {IdMls}", User.Identity?.Name, idMls);
        await mediator.Send(new DeleteMlsCommand(idMls), ct);
        return NoContent();
    }

    [HttpPut("{idMls:int}/status")]
    public async Task<IActionResult> SetActiveStatus(int idMls, [FromBody] SetMlsActiveStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetMlsActiveStatusCommand(idMls, request.IsActive), ct);
        return NoContent();
    }

    [HttpPost("{idMls:int}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApproveMls(int idMls, [FromBody] ApproveMlsRequest request, CancellationToken ct)
    {
        logger.LogInformation("Admin {User} approving MLS {IdMls} for website {IdWebsite}",
            User.Identity?.Name, idMls, request.IdWebsite);
        await mediator.Send(new ApproveMlsCommand(adminApiOpts.Value.BaseUrl, request.IdWebsite, idMls), ct);
        return Ok();
    }

    [HttpGet("without-offices")]
    public async Task<IActionResult> GetMlsWithoutSelectedOffices(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMlsWithoutSelectedOfficesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ Offices â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("{idMls:int}/offices")]
    public async Task<IActionResult> AddOffice(int idMls, [FromBody] AddOfficeRequest request, CancellationToken ct)
    {
        await mediator.Send(new AddMlsOfficeCommand(idMls, request.IdOffices), ct);
        return Ok();
    }

    [HttpDelete("{idMls:int}/offices/{idOffice:int}")]
    public async Task<IActionResult> DeleteOffice(int idMls, int idOffice, CancellationToken ct)
    {
        await mediator.Send(new DeleteMlsOfficeCommand(idOffice), ct);
        return NoContent();
    }

    [HttpPut("{idMls:int}/offices/{idOffice:int}")]
    public async Task<IActionResult> UpdateOffice(int idMls, int idOffice, [FromBody] UpdateOfficeRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateMlsOfficeCommand(idMls, idOffice, request.OfficeStatus), ct);
        return NoContent();
    }

    [HttpPut("{idMls:int}/offices/{idOffice:int}/status")]
    public async Task<IActionResult> UpdateOfficeStatus(int idMls, int idOffice, [FromBody] UpdateOfficeStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateMlsOfficeStatusCommand(idOffice, request.OfficeStatus), ct);
        return NoContent();
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record AddMlsRequest(int IdMls, string MlsName, bool IsNewMls);
public sealed record SetMlsActiveStatusRequest(bool IsActive);
public sealed record ApproveMlsRequest(int IdWebsite);
public sealed record AddOfficeRequest(int[] IdOffices);
public sealed record UpdateOfficeRequest(string? OfficeStatus);
public sealed record UpdateOfficeStatusRequest(string OfficeStatus);

