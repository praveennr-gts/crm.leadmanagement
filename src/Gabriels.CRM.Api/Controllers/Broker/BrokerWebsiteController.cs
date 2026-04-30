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
[Route("api/v{version:apiVersion}/broker/website")]
[Authorize(Roles = "Broker,Admin")]
[EnableRateLimiting("per-user")]
public sealed class BrokerWebsiteController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<BrokerWebsiteController> logger) : ControllerBase
{
    // â”€â”€ Publish / launch workflow â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("publish-button")]
    public async Task<IActionResult> IsPublishButtonEnabled(CancellationToken ct)
    {
        var result = await mediator.Send(new IsBrokerPublishButtonEnabledQuery(currentUser.WebsiteId), ct);
        return Ok(new { enabled = result.Value });
    }

    [HttpGet("purchase-button")]
    public async Task<IActionResult> IsPurchaseButtonEnabled(CancellationToken ct)
    {
        var result = await mediator.Send(new IsBrokerPurchaseButtonEnabledQuery(currentUser.WebsiteId), ct);
        return Ok(new { enabled = result.Value });
    }

    [HttpGet("launch-button")]
    public async Task<IActionResult> IsLaunchButtonEnabled(CancellationToken ct)
    {
        var result = await mediator.Send(new IsBrokerLaunchButtonEnabledQuery(currentUser.WebsiteId), ct);
        return Ok(new { enabled = result.Value });
    }

    [HttpPost("publish")]
    public async Task<IActionResult> Publish(CancellationToken ct)
    {
        logger.LogInformation("Broker {User} publishing website", User.Identity?.Name);
        await mediator.Send(new PublishBrokerWebsiteCommand(currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpPost("launch")]
    public async Task<IActionResult> Launch(CancellationToken ct)
    {
        logger.LogInformation("Broker {User} launching website", User.Identity?.Name);
        await mediator.Send(new LaunchBrokerWebsiteCommand(currentUser.WebsiteId), ct);
        return Ok();
    }

    [HttpGet("last-publish-date")]
    public async Task<IActionResult> GetLastPublishDate(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerLastPublishDateQuery(currentUser.WebsiteId), ct);
        return Ok(new { lastPublishDate = result.Value });
    }

    [HttpGet("launch-info")]
    public async Task<IActionResult> GetLaunchInfo(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerLaunchInfoQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // â”€â”€ Trial period â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("trial-period")]
    public async Task<IActionResult> GetTrialPeriod(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerTrialPeriodQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("trial-period")]
    public async Task<IActionResult> SaveTrialPeriod([FromBody] SaveTrialPeriodRequest request, CancellationToken ct)
    {
        await mediator.Send(new SaveBrokerTrialPeriodCommand(
            currentUser.WebsiteId, request.TrialDays, request.TrialEndDate), ct);
        return NoContent();
    }

    // â”€â”€ Footer text â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("footer-text")]
    public async Task<IActionResult> GetFooterText(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerFooterTextQuery(currentUser.WebsiteId), ct);
        return Ok(new { footerText = result.Value });
    }

    [HttpPut("footer-text")]
    public async Task<IActionResult> SetFooterText([FromBody] SetFooterTextRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetBrokerFooterTextCommand(currentUser.WebsiteId, request.FooterText), ct);
        return NoContent();
    }

    // â”€â”€ Homepage templates â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("homepage-templates")]
    public async Task<IActionResult> GetHomePageTemplates([FromQuery] int? idCategory, CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerHomePageTemplatesQuery(currentUser.WebsiteId, idCategory), ct);
        return Ok(result.Value);
    }

    [HttpGet("homepage-templates/{idTemplate:int}")]
    public async Task<IActionResult> GetHomePageTemplateById(int idTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerHomePageTemplateByIdQuery(currentUser.WebsiteId, idTemplate), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost("homepage-templates")]
    public async Task<IActionResult> SaveHomePageTemplate([FromBody] JsonElement homePageTemplate, CancellationToken ct)
    {
        var result = await mediator.Send(new SaveBrokerHomePageTemplateCommand(currentUser.WebsiteId, homePageTemplate), ct);
        return Ok(new { id = result.Value });
    }

    [HttpPut("homepage-templates/{idTemplate:int}/activate")]
    public async Task<IActionResult> SetActiveHomePageTemplate(int idTemplate, CancellationToken ct)
    {
        await mediator.Send(new SetActiveBrokerHomePageTemplateCommand(currentUser.WebsiteId, idTemplate), ct);
        return NoContent();
    }

    [HttpDelete("homepage-templates/{idTemplate:int}")]
    public async Task<IActionResult> RemoveHomePageTemplate(int idTemplate, CancellationToken ct)
    {
        await mediator.Send(new RemoveBrokerHomePageTemplateCommand(currentUser.WebsiteId, idTemplate), ct);
        return NoContent();
    }

    // â”€â”€ Style guide â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("style-guide")]
    public async Task<IActionResult> GetStyleGuide(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerStyleGuideQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("style-guide")]
    public async Task<IActionResult> SetStyleGuide([FromBody] JsonElement homePageStyleGuide, CancellationToken ct)
    {
        await mediator.Send(new SetBrokerStyleGuideCommand(currentUser.WebsiteId, homePageStyleGuide), ct);
        return NoContent();
    }

    // â”€â”€ Style section â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("style-section")]
    public async Task<IActionResult> GetStyleSection(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerStyleSectionQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("style-section")]
    public async Task<IActionResult> SetStyleSection([FromBody] JsonElement styleSection, CancellationToken ct)
    {
        await mediator.Send(new SetBrokerStyleSectionCommand(currentUser.WebsiteId, styleSection), ct);
        return NoContent();
    }

    // â”€â”€ Setup â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpGet("setup")]
    public async Task<IActionResult> IsSetupCompleted(CancellationToken ct)
    {
        var result = await mediator.Send(new IsBrokerSetupCompletedQuery(currentUser.WebsiteId), ct);
        return Ok(new { completed = result.Value });
    }

    [HttpPut("setup/complete")]
    public async Task<IActionResult> MarkSetupCompleted(CancellationToken ct)
    {
        await mediator.Send(new MarkBrokerSetupCompletedCommand(currentUser.WebsiteId), ct);
        return NoContent();
    }

    // â”€â”€ Address â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

    [HttpPut("address")]
    public async Task<IActionResult> SaveAddress([FromBody] BrokerAddressRequest request, CancellationToken ct)
    {
        await mediator.Send(new SaveBrokerAddressCommand(
            currentUser.WebsiteId, request.Address, request.City, request.State, request.Zipcode), ct);
        return NoContent();
    }
}

// â”€â”€ Request models â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

public sealed record SaveTrialPeriodRequest(int TrialDays, DateOnly? TrialEndDate);
public sealed record SetFooterTextRequest(string FooterText);
public sealed record BrokerAddressRequest(string Address, string City, string State, string Zipcode);

