using Gabriels.CRM.Application.Commands.Broker;
using Gabriels.CRM.Application.Queries.Broker;
using Gabriels.CRM.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers.Broker;

[ApiController]
[Route("api/v{version:apiVersion}/broker/misc")]
[Authorize(Roles = "Broker,Admin")]
[EnableRateLimiting("per-user")]
public sealed class BrokerMiscController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<BrokerMiscController> logger) : ControllerBase
{
    [HttpGet("offices")]
    public async Task<IActionResult> GetOffices(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerOfficesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("offices")]
    public async Task<IActionResult> AddOffice([FromBody] OfficeRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} adding office {Name}", User.Identity?.Name, request.Name);
        var result = await mediator.Send(new AddBrokerOfficeCommand(
            currentUser.WebsiteId,
            request.Name,
            request.Address,
            request.City,
            request.State,
            request.Zip,
            request.Phone,
            request.Latitude,
            request.Longitude), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("offices/{idOffice:int}")]
    public async Task<IActionResult> UpdateOffice(int idOffice, [FromBody] OfficeRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateBrokerOfficeCommand(
            idOffice,
            request.Name,
            request.Address,
            request.City,
            request.State,
            request.Zip,
            request.Phone,
            request.Latitude,
            request.Longitude), ct);
        return NoContent();
    }

    [HttpDelete("offices/{idOffice:int}")]
    public async Task<IActionResult> DeleteOffice(int idOffice, CancellationToken ct)
    {
        await mediator.Send(new DeleteBrokerOfficeCommand(idOffice), ct);
        return NoContent();
    }

    [HttpGet("announcements")]
    public async Task<IActionResult> GetAnnouncements(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerAnnouncementsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("announcements")]
    public async Task<IActionResult> CreateAnnouncement([FromBody] AnnouncementRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} publishing announcement: {Title}", User.Identity?.Name, request.Title);
        var result = await mediator.Send(new CreateBrokerAnnouncementCommand(
            currentUser.WebsiteId,
            request.Title,
            request.Body,
            request.ExpiresOn), ct);
        return Ok(new { id = result.Value });
    }

    [HttpDelete("announcements/{idAnnouncement:int}")]
    public async Task<IActionResult> DeleteAnnouncement(int idAnnouncement, CancellationToken ct)
    {
        await mediator.Send(new DeleteBrokerAnnouncementCommand(idAnnouncement), ct);
        return NoContent();
    }

    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerDocumentsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPost("documents")]
    public async Task<IActionResult> UploadDocument([FromBody] BrokerDocumentRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UploadBrokerDocumentCommand(
            currentUser.WebsiteId,
            request.Title,
            request.Category,
            request.FileUrl), ct);
        return Ok(new { id = result.Value });
    }

    [HttpDelete("documents/{idDocument:int}")]
    public async Task<IActionResult> DeleteDocument(int idDocument, CancellationToken ct)
    {
        await mediator.Send(new DeleteBrokerDocumentCommand(idDocument), ct);
        return NoContent();
    }

    [HttpPost("bulk-email")]
    public async Task<IActionResult> SendBulkEmail([FromBody] BulkEmailRequest request, CancellationToken ct)
    {
        logger.LogInformation("Broker {User} sending bulk email: {Subject}", User.Identity?.Name, request.Subject);
        await mediator.Send(new SendBrokerBulkEmailCommand(
            currentUser.WebsiteId,
            request.Subject,
            request.HtmlBody,
            request.ToRoles), ct);
        return Accepted(new { message = "Bulk email queued." });
    }
}

public sealed record OfficeRequest(
    string Name,
    string Address,
    string City,
    string State,
    string Zip,
    string? Phone,
    decimal? Latitude,
    decimal? Longitude);

public sealed record AnnouncementRequest(string Title, string Body, DateOnly? ExpiresOn);
public sealed record BrokerDocumentRequest(string Title, string Category, string FileUrl);
public sealed record BulkEmailRequest(string Subject, string HtmlBody, string[]? ToRoles);

