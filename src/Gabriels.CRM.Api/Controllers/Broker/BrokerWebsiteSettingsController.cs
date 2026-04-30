using Gabriels.CRM.Application.Commands.Broker;
using Gabriels.CRM.Application.Queries.Broker;
using Gabriels.CRM.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers.Broker;

[ApiController]
[Route("api/v{version:apiVersion}/broker/website-settings")]
[Authorize(Roles = "Broker,Admin")]
[EnableRateLimiting("per-user")]
public sealed class BrokerWebsiteSettingsController(
    IMediator mediator,
    ICurrentUserProvider currentUser) : ControllerBase
{
    // â”€â”€ SEO â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("seo")]
    public async Task<IActionResult> GetSeo(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerSeoQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("seo")]
    public async Task<IActionResult> SetSeo([FromBody] JsonElement seo, CancellationToken ct)
    {
        await mediator.Send(new SetBrokerSeoCommand(currentUser.WebsiteId, seo), ct);
        return NoContent();
    }

    // â”€â”€ Google Analytics â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("google-analytics")]
    public async Task<IActionResult> GetGoogleAnalytics(CancellationToken ct)
    {
        var result = await mediator.Send(new GetGoogleAnalyticsQuery(currentUser.WebsiteId), ct);
        return Ok(new { tagId = result.Value });
    }

    [HttpPut("google-analytics")]
    public async Task<IActionResult> SetGoogleAnalytics([FromBody] SetGoogleAnalyticsRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetGoogleAnalyticsCommand(currentUser.WebsiteId, request.GoogleAnalyticsTagId), ct);
        return NoContent();
    }

    // â”€â”€ Google Tag Manager â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("google-tag-manager")]
    public async Task<IActionResult> GetGoogleTagManager(CancellationToken ct)
    {
        var result = await mediator.Send(new GetGoogleTagManagerQuery(currentUser.WebsiteId), ct);
        return Ok(new { tagManagerId = result.Value });
    }

    [HttpPut("google-tag-manager")]
    public async Task<IActionResult> SetGoogleTagManager([FromBody] SetGoogleTagManagerRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetGoogleTagManagerCommand(currentUser.WebsiteId, request.GoogleTagManagerId), ct);
        return NoContent();
    }

    // â”€â”€ Google Maps â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("google-maps")]
    public async Task<IActionResult> GetGoogleMaps(CancellationToken ct)
    {
        var result = await mediator.Send(new GetGoogleMapsQuery(currentUser.WebsiteId), ct);
        return Ok(new { apiKey = result.Value });
    }

    [HttpPut("google-maps")]
    public async Task<IActionResult> SetGoogleMaps([FromBody] SetGoogleMapsRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetGoogleMapsCommand(currentUser.WebsiteId, request.GoogleMapsApiKey), ct);
        return NoContent();
    }

    // â”€â”€ Domain â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("domain")]
    public async Task<IActionResult> GetDomainName(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerDomainNameQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("domain")]
    public async Task<IActionResult> SetDomainName([FromBody] BrokerSetDomainNameRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetBrokerDomainNameCommand(currentUser.WebsiteId, request.DomainName), ct);
        return NoContent();
    }

    [HttpGet("domain/status")]
    public async Task<IActionResult> GetDomainStatus(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerDomainStatusQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ SSL â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("ssl")]
    public async Task<IActionResult> GetSslStatus(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerSslStatusQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("ssl")]
    public async Task<IActionResult> SetSslCertificate([FromBody] SetSslRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetBrokerSslCertificateCommand(currentUser.WebsiteId, request.IsSslAdded), ct);
        return NoContent();
    }

    [HttpGet("ssl/ticket-status")]
    public async Task<IActionResult> GetSslTicketStatus(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerSslTicketStatusQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SetGoogleAnalyticsRequest(string? GoogleAnalyticsTagId);
public sealed record SetGoogleTagManagerRequest(string? GoogleTagManagerId);
public sealed record SetGoogleMapsRequest(string? GoogleMapsApiKey);
public sealed record BrokerSetDomainNameRequest(string DomainName);
public sealed record SetSslRequest(bool IsSslAdded);

