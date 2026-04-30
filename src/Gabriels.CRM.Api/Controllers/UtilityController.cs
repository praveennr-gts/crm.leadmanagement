using Gabriels.CRM.Application.Commands.Utility;
using Gabriels.CRM.Application.Queries.Utility;
using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/utility")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class UtilityController(IMediator mediator, ICurrentUserProvider currentUser, ILogger<UtilityController> logger) : ControllerBase
{
    // â”€â”€ Template preview â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("preview/email-template")]
    public async Task<IActionResult> PreviewEmailTemplate([FromBody] PreviewTemplateRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new PreviewEmailTemplateCommand(request.IdTemplate, request.IdContact, request.Html, currentUser.WebsiteId), ct);
        return Ok(new { html = result.Value });
    }

    [HttpPost("preview/generated-template")]
    public async Task<IActionResult> PreviewGeneratedTemplate([FromBody] PreviewTemplateRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new PreviewGeneratedTemplateCommand(request.IdTemplate, request.IdContact, request.Html, currentUser.WebsiteId), ct);
        return Ok(new { html = result.Value });
    }

    [HttpPost("preview/campaign-email/{idCampaignEmail:int}")]
    public async Task<IActionResult> GetCampaignEmailById(int idCampaignEmail, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignEmailByIdQuery(idCampaignEmail, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ Template generation â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("generate-template")]
    public async Task<IActionResult> GenerateTemplate([FromBody] GenerateTemplateRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new GenerateTemplateCommand(request.IdTemplate, request.IdContact, request.Data, currentUser.WebsiteId), ct);
        return Ok(new { html = result.Value });
    }

    // â”€â”€ PDF processing â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("pdf/process")]
    public async Task<IActionResult> ProcessPdfBrochure([FromBody] PdfBrochureRequest request, CancellationToken ct)
    {
        logger.LogInformation("PDF brochure processing by {User}", User.Identity?.Name);
        await mediator.Send(new ProcessPdfBrochureCommand(request.IdListing, request.Options, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpPost("pdf/email")]
    public async Task<IActionResult> EmailPdfBrochure([FromBody] PdfBrochureRequest request, CancellationToken ct)
    {
        await mediator.Send(new EmailPdfBrochureCommand(request.IdListing, request.Options, currentUser.WebsiteId, currentUser.UserId), ct);
        return Ok();
    }

    [HttpPost("pdf/share")]
    public async Task<IActionResult> SharePdfBrochure([FromBody] PdfBrochureRequest request, CancellationToken ct)
    {
        await mediator.Send(new SharePdfBrochureCommand(request.IdListing, request.Options, currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpPost("pdf/temp-store")]
    public async Task<IActionResult> TempStorePdfBrochure([FromBody] PdfBrochureRequest request, CancellationToken ct)
    {
        await mediator.Send(new TempStorePdfBrochureCommand(request.IdListing, request.Options, currentUser.WebsiteId), ct);
        return Ok();
    }

    // â”€â”€ Image conversion â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("convert-to-image")]
    public async Task<IActionResult> ConvertToImageAndUpload([FromBody] ConvertToImageRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new ConvertToImageCommand(request.Html, request.Options, currentUser.WebsiteId), ct);
        return Ok(new { imageUrl = result.Value });
    }

    // â”€â”€ Email testing â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("send-test-email")]
    public async Task<IActionResult> SendTestEmail([FromBody] TestEmailRequest request, CancellationToken ct)
    {
        logger.LogInformation("Test email by {User} to {Email}", User.Identity?.Name, request.ToEmail);
        await mediator.Send(new SendTestEmailCommand(request.ToEmail, request.IdTemplate, request.IdContact, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok();
    }

    // â”€â”€ Domain checking â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("check-domain")]
    public async Task<IActionResult> CheckDomainNames([FromBody] CheckDomainRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckDomainNamesCommand(request.DomainNames, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ Social counts â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("social-counts")]
    public async Task<IActionResult> GetSocialCounts([FromQuery] int idCampaign, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignSocialCountsQuery(idCampaign, currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ Listing alert preview â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("preview/listing-alert")]
    public async Task<IActionResult> PreviewListingAlertResults([FromBody] JsonElement filters, CancellationToken ct)
    {
        var result = await mediator.Send(new PreviewListingAlertResultsCommand(filters, currentUser.WebsiteId), ct);
        return result.Value is null ? Ok(new { }) : Content(result.Value, "application/json");
    }

    // â”€â”€ Marketing request â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("marketing-request")]
    public async Task<IActionResult> SubmitMarketingRequest([FromBody] JsonElement request, CancellationToken ct)
    {
        await mediator.Send(new SubmitMarketingRequestCommand(request, currentUser.UserId, currentUser.WebsiteId), ct);
        return Ok();
    }

    // â”€â”€ Site setup (admin) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPost("site-setup/beta-cms")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CompleteBetaSiteCmsSetup([FromBody] SiteSetupRequest request, CancellationToken ct)
    {
        await mediator.Send(new CompleteBetaSiteCmsSetupCommand(request.IdWebsite, request.Options), ct);
        return Ok();
    }

    [HttpPost("site-setup/beta")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CompleteBetaSiteSetup([FromBody] SiteSetupRequest request, CancellationToken ct)
    {
        await mediator.Send(new CompleteBetaSiteSetupCommand(request.IdWebsite, request.Options), ct);
        return Ok();
    }

    [HttpPost("site-setup/admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ConfigureAdminSetup([FromBody] SiteSetupRequest request, CancellationToken ct)
    {
        await mediator.Send(new ConfigureAdminSetupCommand(request.IdWebsite, request.Options), ct);
        return Ok();
    }

    [HttpPost("site-setup/generate-id")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GenerateIdWebsite([FromBody] SiteSetupRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new GenerateIdWebsiteCommand(request.IdWebsite, request.Options), ct);
        return Ok(new { idWebsite = result.Value });
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record PreviewTemplateRequest(int? IdTemplate, int? IdContact, string? Html);
public sealed record GenerateTemplateRequest(int IdTemplate, int? IdContact, JsonElement? Data);
public sealed record PdfBrochureRequest(int IdListing, string? Options);
public sealed record ConvertToImageRequest(string Html, string? Options);
public sealed record TestEmailRequest(string ToEmail, int IdTemplate, int? IdContact);
public sealed record CheckDomainRequest(string[] DomainNames);
public sealed record SiteSetupRequest(int IdWebsite, JsonElement? Options);

