using Gabriels.CRM.Application.Commands.ListingDocuments;
using Gabriels.CRM.Application.Queries.ListingDocuments;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/listing-documents")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ListingDocumentsController(IMediator mediator, ICurrentUserProvider currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? idListing, CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingDocumentsQuery(idListing, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("types")]
    public async Task<IActionResult> GetTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingDocumentTypesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] ListingDocumentRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddListingDocumentCommand(
            request.IdListing, request.IdDocumentType, request.Name, request.Url,
            currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("{idDocument:int}")]
    public async Task<IActionResult> Update(int idDocument, [FromBody] ListingDocumentRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateListingDocumentCommand(idDocument, request.IdDocumentType, request.Name, request.Url), ct);
        return NoContent();
    }

    [HttpDelete("{idDocument:int}")]
    public async Task<IActionResult> Delete(int idDocument, CancellationToken ct)
    {
        await mediator.Send(new DeleteListingDocumentCommand(idDocument), ct);
        return NoContent();
    }

    [HttpDelete("email-template")]
    public async Task<IActionResult> DeleteEmailTemplate([FromBody] DeleteEmailTemplateRequest request, CancellationToken ct)
    {
        await mediator.Send(new DeleteListingEmailTemplateCommand(request.IdListing, request.IdEmailTemplate), ct);
        return NoContent();
    }

    [HttpDelete("mk-automation")]
    public async Task<IActionResult> DeleteMkAutomationDocuments([FromQuery] int idListing, CancellationToken ct)
    {
        await mediator.Send(new DeleteMkAutomationListingDocumentsCommand(idListing), ct);
        return NoContent();
    }

    [HttpPost("{idDocument:int}/clone-aq-task")]
    public async Task<IActionResult> CloneAqTask(int idDocument, CancellationToken ct)
    {
        await mediator.Send(new CloneAqTaskCommand(idDocument, currentUser.UserId), ct);
        return Ok();
    }

    [HttpPost("{idDocument:int}/approval-task-print")]
    public async Task<IActionResult> AddApprovalTaskPrint(int idDocument, [FromBody] JsonElement request, CancellationToken ct)
    {
        await mediator.Send(new AddApprovalTaskPrintCommand(idDocument, request, currentUser.UserId), ct);
        return Ok();
    }

    [HttpPost("xpressdocs")]
    public async Task<IActionResult> InitiateXpressDocsPrintOrder([FromBody] XpressDocsRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new InitiateXpressDocsPrintOrderCommand(
            request.IdListing, request.IdDocument, request.Options, currentUser.WebsiteId), ct);
        return Ok(new { redirectUrl = result.Value });
    }

    [HttpPost("my-marketing-matters")]
    public async Task<IActionResult> ConnectToMyMarketingMatters(CancellationToken ct)
    {
        var result = await mediator.Send(new ConnectToMyMarketingMattersCommand(currentUser.WebsiteId, currentUser.UserId), ct);
        return Ok(new { redirectUrl = result.Value });
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record ListingDocumentRequest(int IdListing, int IdDocumentType, string? Name, string? Url);
public sealed record DeleteEmailTemplateRequest(int IdListing, int IdEmailTemplate);
public sealed record XpressDocsRequest(int IdListing, int IdDocument, string? Options);

