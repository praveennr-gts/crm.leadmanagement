using Gabriels.CRM.Application.Commands.Configuration;
using Gabriels.CRM.Application.Queries.Configuration;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/configuration")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class ConfigurationController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<ConfigurationController> logger) : ControllerBase
{
    // ── Core configuration ─────────────────────────────────────────────────

    [HttpGet("validators")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetValidatorConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetValidatorConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("docusign")]
    public async Task<IActionResult> GetDocuSignConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDocuSignConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("menu-links")]
    public async Task<IActionResult> GetMenuLinks(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMenuLinksQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("campaign-email-limits")]
    public async Task<IActionResult> GetCampaignEmailLimits(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCampaignEmailLimitsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("listing-enhancement")]
    public async Task<IActionResult> GetListingEnhancementConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingEnhancementConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Widget configurations ──────────────────────────────────────────────

    [HttpGet("widgets/dashboard")]
    public async Task<IActionResult> GetDashboardWidgetsConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDashboardWidgetsConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/lead-summary")]
    public async Task<IActionResult> GetLeadSummaryConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadSummaryConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/stats")]
    public async Task<IActionResult> GetWidgetsStatsConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetWidgetsStatsConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/duplicated-contacts")]
    public async Task<IActionResult> GetDuplicatedContactsWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDuplicatedContactsWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/duplicated-contacts-notification")]
    public async Task<IActionResult> GetDuplicatedContactsNotificationWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDuplicatedContactsNotificationWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/recent-inquiries")]
    public async Task<IActionResult> GetRecentInquiriesWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRecentInquiriesWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/sales-pipeline")]
    public async Task<IActionResult> GetSalesPipelineWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSalesPipelineWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/calendar-events")]
    public async Task<IActionResult> GetCalendarEventsWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCalendarEventsWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/new-listings")]
    public async Task<IActionResult> GetNewListingsWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetNewListingsWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/market-pulse")]
    public async Task<IActionResult> GetMarketPulseWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMarketPulseWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("widgets/news")]
    public async Task<IActionResult> GetNewsWidgetConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetNewsWidgetConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("contact-manager-columns")]
    public async Task<IActionResult> GetContactManagerColumnsConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactManagerColumnsConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Dropdown lookups ───────────────────────────────────────────────────

    [HttpGet("property-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetPropertyTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPropertyTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("lifestyles")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetLifeStyles(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLifeStylesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("channels")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetChannels(CancellationToken ct)
    {
        var result = await mediator.Send(new GetChannelsQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("client-customer-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetClientCustomerTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetClientCustomerTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("property-description-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetPropertyDescriptionTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPropertyDescriptionTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("contact-secondary-owner")]
    public async Task<IActionResult> GetContactSecondaryOwnerConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactSecondaryOwnerConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("follow-up-lead")]
    public async Task<IActionResult> GetFollowUpLeadConfiguration(CancellationToken ct)
    {
        var result = await mediator.Send(new GetFollowUpLeadConfigurationQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("contact-statuses")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetContactStatuses(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactStatusesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("property-purposes")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetPropertyPurposes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPropertyPurposesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("contact-titles")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetContactTitles(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContactTitlesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("user-statuses")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetUserStatuses(CancellationToken ct)
    {
        var result = await mediator.Send(new GetUserStatusesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("buyer-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetBuyerTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetBuyerTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("listing-entry-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetListingEntryTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetListingEntryTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("alert-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetAlertTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAlertTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("level-of-interest")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetLevelOfInterest(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLevelOfInterestQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("lead-types")]
    public async Task<IActionResult> GetLeadTypeByContext(CancellationToken ct)
    {
        var result = await mediator.Send(new GetLeadTypeByContextQuery(currentUser.WebsiteId, currentUser.ContextId), ct);
        return Ok(result.Value);
    }

    [HttpGet("phone-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetPhoneTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPhoneTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("ssl-ticket-status-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetSSLTicketStatusTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSSLTicketStatusTypesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("homepage-template-categories")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetHomePageTemplateCategories(CancellationToken ct)
    {
        var result = await mediator.Send(new GetHomePageTemplateCategoriesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("register-user-cities")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetRegisterUserCities(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRegisterUserCitiesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpGet("payment-types")]
    [OutputCache(PolicyName = "listings")]
    public async Task<IActionResult> GetPaymentTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetPaymentTypesQuery(), ct);
        return Ok(result.Value);
    }

    // ── Admin write ────────────────────────────────────────────────────────

    [HttpPut("{key}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string key, [FromBody] UpdateConfigRequest request, CancellationToken ct)
    {
        logger.LogInformation("Config update: {Key} = {Value} by {User}", key, request.Value, User.Identity?.Name);
        await mediator.Send(new UpdateConfigurationCommand(key, request.Value), ct);
        return NoContent();
    }
}

public sealed record UpdateConfigRequest(string Value);
