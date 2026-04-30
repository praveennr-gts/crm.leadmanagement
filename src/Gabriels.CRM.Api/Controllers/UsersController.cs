using Gabriels.CRM.Application.Commands.Users;
using Gabriels.CRM.Application.Queries.Users;
using Gabriels.CRM.Shared.ContextProviders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace Gabriels.CRM.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/users")]
[Authorize]
[EnableRateLimiting("per-user")]
public sealed class UsersController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    ILogger<UsersController> logger) : ControllerBase
{
    // ── Own profile ────────────────────────────────────────────────────────

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var result = await mediator.Send(new GetApplicationUserQuery(currentUser.UserId), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] JsonElement request, CancellationToken ct)
    {
        logger.LogInformation("User {Name} updating profile", User.Identity?.Name);
        await mediator.Send(new UpdateApplicationUserCommand(currentUser.UserId, request), ct);
        return NoContent();
    }

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        if (request.NewPassword != request.ConfirmPassword)
            return BadRequest(new { message = "Passwords do not match." });
        await mediator.Send(new ChangePasswordCommand(currentUser.UserId, request.CurrentPassword, request.NewPassword), ct);
        return NoContent();
    }

    [HttpPost("me/help-visibility")]
    public async Task<IActionResult> SetHelpVisibility([FromBody] SetHelpVisibilityRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetHelpVisibilityCommand(currentUser.UserId, request.Visible), ct);
        return NoContent();
    }

    // ── Context ────────────────────────────────────────────────────────────

    [HttpGet("me/context")]
    public async Task<IActionResult> GetContextData(CancellationToken ct)
    {
        var result = await mediator.Send(new GetContextDataQuery(currentUser.UserId), ct);
        return Ok(result.Value);
    }

    [HttpPut("me/context")]
    public async Task<IActionResult> SetContextData([FromBody] JsonElement contextData, CancellationToken ct)
    {
        await mediator.Send(new SetContextDataCommand(currentUser.UserId, contextData), ct);
        return NoContent();
    }

    [HttpGet("me/contact-info")]
    public async Task<IActionResult> GetAgentContactInfo(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentContactInfoQuery(currentUser.UserId), ct);
        return Ok(result.Value);
    }

    [HttpGet("me/utility-context")]
    public async Task<IActionResult> GetUtilityServiceContext(CancellationToken ct)
    {
        var result = await mediator.Send(new GetUtilityServiceContextQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Pipeline ───────────────────────────────────────────────────────────

    [HttpGet("me/pipeline/sales")]
    public async Task<IActionResult> GetSalesPipelineInfo(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSalesPipelineInfoQuery(currentUser.UserId), ct);
        return Ok(result.Value);
    }

    [HttpGet("me/pipeline/rentals")]
    public async Task<IActionResult> GetRentalsPipelineInfo(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRentalsPipelineInfoQuery(currentUser.UserId), ct);
        return Ok(result.Value);
    }

    // ── Subscriptions ──────────────────────────────────────────────────────

    [HttpGet("me/subscriptions")]
    public async Task<IActionResult> GetMyActiveSubscriptions(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMyActiveSubscriptionsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("me/recurring-payments")]
    public async Task<IActionResult> GetRecurringPayments(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRecurringPaymentsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Domain management ──────────────────────────────────────────────────

    [HttpGet("me/domain")]
    public async Task<IActionResult> GetDomainName(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentDomainNameQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpPut("me/domain")]
    public async Task<IActionResult> SetDomainName([FromBody] SetDomainNameRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetAgentDomainNameCommand(currentUser.WebsiteId, request.DomainName), ct);
        return NoContent();
    }

    [HttpGet("me/domain/status")]
    public async Task<IActionResult> GetDomainStatus(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentDomainStatusQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Feedback ───────────────────────────────────────────────────────────

    [HttpGet("me/feedback/show")]
    public async Task<IActionResult> IsDisplayFeedbackModel([FromQuery] string product, CancellationToken ct)
    {
        var result = await mediator.Send(new IsFeedbackDisplayedQuery(currentUser.UserId, product), ct);
        return Ok(new { display = result.Value });
    }

    [HttpPost("me/feedback")]
    public async Task<IActionResult> SaveFeedback([FromBody] SaveFeedbackRequest request, CancellationToken ct)
    {
        await mediator.Send(new SaveFeedbackCommand(currentUser.UserId, request.Product, request.Rating, request.Comment), ct);
        return Ok();
    }

    // ── Data link / email verification ────────────────────────────────────

    [HttpGet("me/data-link/completed")]
    public async Task<IActionResult> IsDataLinkCompleted(CancellationToken ct)
    {
        var result = await mediator.Send(new IsDataLinkCompletedQuery(currentUser.UserId), ct);
        return Ok(new { completed = result.Value });
    }

    [HttpPost("me/data-link/close")]
    public async Task<IActionResult> CloseDataLinkModal(CancellationToken ct)
    {
        await mediator.Send(new CloseDataLinkModalCommand(currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("me/data-link/send-email")]
    public async Task<IActionResult> SendDataLinkNotCompletedEmail(CancellationToken ct)
    {
        await mediator.Send(new SendDataLinkNotCompletedEmailCommand(currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPost("me/resend-verification")]
    public async Task<IActionResult> ResendVerificationEmail(CancellationToken ct)
    {
        await mediator.Send(new ResendVerificationEmailCommand(currentUser.UserId), ct);
        return NoContent();
    }

    // ── SSO / CMS URLs ─────────────────────────────────────────────────────

    [HttpGet("sso/real-estate-listings")]
    public async Task<IActionResult> GetSsoUrlRealEstateListings(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSsoRedirectUrlQuery(currentUser.WebsiteId, "real-estate-listings"), ct);
        return Ok(new { url = result.Value });
    }

    [HttpGet("sso/homepage-carousel")]
    public async Task<IActionResult> GetSsoUrlHomepageCarousel(CancellationToken ct)
    {
        var result = await mediator.Send(new GetSsoRedirectUrlQuery(currentUser.WebsiteId, "homepage-carousel"), ct);
        return Ok(new { url = result.Value });
    }

    [HttpGet("sso/cms-website")]
    public async Task<IActionResult> GetCmsWebsiteRedirect(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCmsWebsiteRedirectUrlQuery(currentUser.WebsiteId), ct);
        return Ok(new { url = result.Value });
    }

    [HttpPost("sso/send-login")]
    public async Task<IActionResult> SendSsoLoginData([FromBody] SendSsoLoginRequest request, CancellationToken ct)
    {
        await mediator.Send(new SendSsoLoginDataCommand(currentUser.UserId, request.Provider, request.TargetUrl), ct);
        return Ok();
    }

    // ── Welcome cards ──────────────────────────────────────────────────────

    [HttpPost("{idUser:int}/welcome-card")]
    public async Task<IActionResult> SendWelcomeCard(int idUser, CancellationToken ct)
    {
        await mediator.Send(new SendWelcomeCardCommand(idUser), ct);
        return NoContent();
    }

    // ── Messages ───────────────────────────────────────────────────────────

    [HttpGet("messages")]
    public async Task<IActionResult> GetAllMessages(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllMessagesQuery(currentUser.UserId), ct);
        return Ok(result.Value);
    }

    [HttpPost("messages")]
    public async Task<IActionResult> PushMessage([FromBody] PushMessageRequest request, CancellationToken ct)
    {
        await mediator.Send(new PushMessageCommand(currentUser.UserId, request.IdRecipient, request.Message), ct);
        return Ok();
    }

    [HttpPost("messages/sms")]
    public async Task<IActionResult> PushLeadSmsMessage([FromBody] PushSmsRequest request, CancellationToken ct)
    {
        await mediator.Send(new PushLeadSmsMessageCommand(currentUser.UserId, request.IdLead, request.Message), ct);
        return Ok();
    }

    // ── Agent lookup ──────────────────────────────────────────────────────

    [HttpGet("agents")]
    public async Task<IActionResult> GetAgentsBySearchTerm([FromQuery] string? searchTerm, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsBySearchTermQuery(currentUser.WebsiteId, searchTerm), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/company")]
    public async Task<IActionResult> GetCompanyAgentsBySearchTerm([FromQuery] string? searchTerm, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCompanyAgentsBySearchTermQuery(currentUser.WebsiteId, searchTerm), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/by-team/{idTeam:int}")]
    public async Task<IActionResult> GetAgentsByTeam(int idTeam, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsByTeamQuery(currentUser.WebsiteId, idTeam), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/by-team-leader/{idLeader:int}")]
    public async Task<IActionResult> GetAgentsByTeamLeader(int idLeader, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsByTeamLeaderQuery(currentUser.WebsiteId, idLeader), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/by-account-data")]
    public async Task<IActionResult> GetAgentsByAccountData([FromQuery] AgentAccountDataFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsByAccountDataQuery(currentUser.WebsiteId, filter.Term, filter.IdRegion, filter.IdOffice, filter.IdRole), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/by-region/{idRegion:int}")]
    public async Task<IActionResult> GetAgentsByRegion(int idRegion, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsByRegionQuery(currentUser.WebsiteId, idRegion), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/by-role/{idRole:int}")]
    public async Task<IActionResult> GetAgentsByRole(int idRole, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsByRoleQuery(currentUser.WebsiteId, idRole), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/for-report-filter")]
    public async Task<IActionResult> GetAgentsForReportFilter(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsForReportFilterQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/by-mls-or-email")]
    public async Task<IActionResult> GetAgentByMlsOrEmail([FromQuery] string query, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentByMlsOrEmailQuery(currentUser.WebsiteId, query), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost("agents/by-ids")]
    public async Task<IActionResult> GetAgentsByIds([FromBody] GetAgentsByIdsRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsByIdsQuery(currentUser.WebsiteId, request.IdUsers), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/with-or-without-accounts")]
    public async Task<IActionResult> GetAgentsWithOrWithoutAccounts([FromQuery] AgentAccountDataFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAgentsWithOrWithoutAccountsQuery(currentUser.WebsiteId, filter.Term, filter.IdRegion, filter.IdOffice, filter.IdRole), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/broker-with-or-without-accounts")]
    public async Task<IActionResult> GetBrokerAgentsWithOrWithoutAccounts([FromQuery] AgentAccountDataFilter filter, CancellationToken ct)
    {
        var result = await mediator.Send(new GetBrokerAgentsWithOrWithoutAccountsQuery(currentUser.WebsiteId, filter.Term, filter.IdRegion, filter.IdOffice, filter.IdRole), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/de-clearing-center")]
    public async Task<IActionResult> GetDEClearingCenterUsers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDEClearingCenterUsersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/de-city-realty")]
    public async Task<IActionResult> GetDECityRealtyUsers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDECityRealtyUsersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("agents/de-all")]
    public async Task<IActionResult> GetDEAllUsers(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDEAllUsersQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    // ── Teams ──────────────────────────────────────────────────────────────

    [HttpGet("teams")]
    public async Task<IActionResult> GetTeams(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTeamsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("teams/{idTeam:int}/agents")]
    public async Task<IActionResult> GetTeamAgents(int idTeam, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTeamAgentsQuery(currentUser.WebsiteId, idTeam), ct);
        return Ok(result.Value);
    }

    // ── Regions / offices / roles ─────────────────────────────────────────

    [HttpGet("regions")]
    public async Task<IActionResult> GetRegions(CancellationToken ct)
    {
        var result = await mediator.Send(new GetRegionsQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("regions/search")]
    public async Task<IActionResult> GetRegionsByTerm([FromQuery] string term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRegionsByTermQuery(currentUser.WebsiteId, term), ct);
        return Ok(result.Value);
    }

    [HttpGet("offices")]
    public async Task<IActionResult> GetOffices(CancellationToken ct)
    {
        var result = await mediator.Send(new GetOfficesQuery(currentUser.WebsiteId), ct);
        return Ok(result.Value);
    }

    [HttpGet("offices/search")]
    public async Task<IActionResult> GetOfficesByTerm([FromQuery] string term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetOfficesByTermQuery(currentUser.WebsiteId, term), ct);
        return Ok(result.Value);
    }

    [HttpGet("roles/search")]
    public async Task<IActionResult> GetRolesByTerm([FromQuery] string term, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRolesByTermQuery(currentUser.WebsiteId, term), ct);
        return Ok(result.Value);
    }

    // ── Admin ──────────────────────────────────────────────────────────────

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var result = await mediator.Send(new SearchUsersQuery(page, pageSize), ct);
        return Ok(result.Value);
    }

    [HttpGet("{idUser:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(int idUser, CancellationToken ct)
    {
        var result = await mediator.Send(new GetUserQuery(idUser), ct);
        return result.Value is null ? NotFound() : Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateUserCommand(request.FirstName, request.LastName, request.Email, request.Role), ct);
        return Ok(new { idUser = result.Value });
    }

    [HttpDelete("{idUser:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int idUser, CancellationToken ct)
    {
        logger.LogInformation("User deactivation {Id} by {Admin}", idUser, User.Identity?.Name);
        await mediator.Send(new DeleteUserCommand(idUser), ct);
        return NoContent();
    }

    [HttpGet("roles")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserRoles(CancellationToken ct)
    {
        var result = await mediator.Send(new GetUserRolesQuery(), ct);
        return Ok(result.Value);
    }

    [HttpPut("bulk/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateBulkStatus([FromBody] BulkUserStatusRequest request, CancellationToken ct)
    {
        await mediator.Send(new UpdateBulkUserStatusCommand(request.IdUsers, request.Status), ct);
        return NoContent();
    }

    [HttpGet("can-login-as/{idUser:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CanLoginAs(int idUser, CancellationToken ct)
    {
        var result = await mediator.Send(new CanLoginAsQuery(currentUser.UserId, idUser), ct);
        return Ok(new { canLogin = result.Value });
    }

    [HttpGet("allow-site-setup/{idLead:int}")]
    public async Task<IActionResult> AllowSiteSetup(int idLead, CancellationToken ct)
    {
        var result = await mediator.Send(new AllowSiteSetupQuery(idLead, currentUser.WebsiteId), ct);
        return Ok(new { allowed = result.Value });
    }

    // ── Auth tokens ────────────────────────────────────────────────────────

    [HttpGet("temp-token")]
    public async Task<IActionResult> GetTempToken(CancellationToken ct)
    {
        var result = await mediator.Send(new GetTempAuthTokenQuery(currentUser.UserId), ct);
        return Ok(result.Value);
    }

    [HttpGet("validate-exchange")]
    public async Task<IActionResult> IsValidExchangeAccount([FromQuery] string email, CancellationToken ct)
    {
        var result = await mediator.Send(new IsValidExchangeAccountQuery(email), ct);
        return Ok(new { valid = result.Value });
    }

    // ── Static page ────────────────────────────────────────────────────────

    [HttpGet("static-page")]
    public async Task<IActionResult> GetStaticPage([FromQuery] string? page, CancellationToken ct)
    {
        var result = await mediator.Send(new GetStaticPageQuery(page), ct);
        return Ok(result.Value);
    }

    // ── Registration ───────────────────────────────────────────────────────

    [HttpPost("register/city-homes")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterCityHomesUser([FromBody] JsonElement registration, CancellationToken ct)
    {
        var result = await mediator.Send(new RegisterCityHomesUserCommand(registration), ct);
        return Ok(new { idUser = result.Value });
    }

    [HttpGet("customer-document-types")]
    public async Task<IActionResult> GetCustomerDocumentTypes(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCustomerDocumentTypesQuery(), ct);
        return Ok(result.Value);
    }

    // ── Password reset (public) ────────────────────────────────────────────

    [HttpGet("reset-password/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidateResetToken(string token, CancellationToken ct)
    {
        var result = await mediator.Send(new ValidateResetTokenQuery(token), ct);
        return Ok(new { valid = result.Value });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestPasswordReset([FromBody] PasswordResetRequest request, CancellationToken ct)
    {
        await mediator.Send(new RequestPasswordResetCommand(request.Email), ct);
        return Ok();
    }
}

// ── Request models ─────────────────────────────────────────────────────────

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);
public sealed record SetHelpVisibilityRequest(bool Visible);
public sealed record SetDomainNameRequest(string DomainName);
public sealed record SaveFeedbackRequest(string Product, int Rating, string? Comment);
public sealed record SendSsoLoginRequest(string Provider, string? TargetUrl);
public sealed record PushMessageRequest(int IdRecipient, string Message);
public sealed record PushSmsRequest(int IdLead, string Message);
public sealed record GetAgentsByIdsRequest(int[] IdUsers);
public sealed record BulkUserStatusRequest(int[] IdUsers, int Status);
public sealed record AgentAccountDataFilter(string? Term, int? IdRegion, int? IdOffice, int? IdRole);
public sealed record CreateUserRequest(string FirstName, string LastName, string Email, string? Role);
public sealed record PasswordResetRequest(string Email);
