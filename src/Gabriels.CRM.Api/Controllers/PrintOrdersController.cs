using Gabriels.CRM.Application.Commands.PrintOrders;
using Gabriels.CRM.Application.Queries.PrintOrders;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/print-orders")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class PrintOrdersController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPrintOrdersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("{idOrder:int}/status")]
    public async Task<IActionResult> UpdateStatus(int idOrder, [FromBody] PrintOrderStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdatePrintOrderStatusCommand(idOrder, request.Status), ct);
        return NoContent();
    }
}

public sealed record PrintOrderStatusRequest(int Status);

