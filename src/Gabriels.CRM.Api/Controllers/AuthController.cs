using Gabriels.CRM.Application.Commands.Auth;
using Gabriels.CRM.Application.Queries.Auth;
using Gabriels.CRM.Shared.ContextProviders;
using Gabriels.CRM.Shared.Options;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Gabriels.CRM.Api.Controllers;

/// <summary>
/// Replaces AuthenticationHandler.ashx + AuthHandler.ashx (SSO) + ImpersonateHandler.ashx +
/// the web.config rewrite rules: session_ping, session_logout, login_with_email, impersonate,
/// email_confirmation, data_link_not_completed, new_email_confirmation,
/// create_agent_from_marketing_email, OLR, ListHub, CloudCMA, ToolkitCMA, Xpressdocs,
/// google_oauth, office365_oauth, buyside_oauth.
/// SAML SP/IdP flows (SSO→SamlAuthenticationHandler, saml/sp→SamlHandler,
/// saml/xpressdocs, saml/dotloop, SamlLoginHandler) are handled by Sustainsys middleware.
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/auth")]
public sealed class AuthController(
    IMediator mediator,
    ICurrentUserProvider currentUser,
    IOptions<JwtOptions> jwtOpts,
    ILogger<AuthController> logger) : ControllerBase
{
    // ── Core login / logout ────────────────────────────────────────────────

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        logger.LogInformation("Login attempt for {Email}", request.Email);
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Unauthorized(new { message = "Invalid credentials." });

        var result = await mediator.Send(new AuthenticateUserQuery(request.Email, request.Password), ct);
        if (!result.IsSuccess || result.Value is null)
            return Unauthorized(new { message = "Invalid credentials." });

        var auth = result.Value;
        var token = IssueJwt(auth.Email, auth.Roles, [
            new("idContext", auth.ContextId.ToString()),
            new("idWebsite", auth.WebsiteId.ToString())
        ]);
        return Ok(new { token, expiresIn = jwtOpts.Value.ExpiryMinutes * 60 });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        logger.LogInformation("User {Email} logged out", User.Identity?.Name);
        return NoContent();
    }

    [HttpPost("refresh")]
    [Authorize]
    public IActionResult RefreshToken()
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
        return Ok(new { token = IssueJwt(email, roles), expiresIn = jwtOpts.Value.ExpiryMinutes * 60 });
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        email   = User.FindFirstValue(ClaimTypes.Email),
        name    = User.Identity?.Name,
        roles   = User.FindAll(ClaimTypes.Role).Select(c => c.Value),
        context = User.FindFirstValue("idContext"),
        website = User.FindFirstValue("idWebsite")
    });

    [HttpGet("ping")]
    [Authorize]
    public IActionResult Ping() => Ok(new { authenticated = true });

    // ── Context switching ──────────────────────────────────────────────────

    [HttpPost("context/{idContext:int}")]
    [Authorize]
    public async Task<IActionResult> SwitchContext(int idContext, CancellationToken ct)
    {
        var valid = await mediator.Send(new ValidateContextAccessQuery(currentUser.UserId, idContext), ct);
        if (!valid.IsSuccess || !valid.Value)
            return Forbid();

        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
        var token = IssueJwt(email, roles, extraClaims: [new("idContext", idContext.ToString())]);
        logger.LogInformation("Context switched to {IdContext} for {Email}", idContext, email);
        return Ok(new { token, idContext });
    }

    // ── Registration ───────────────────────────────────────────────────────

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        logger.LogInformation("Registration attempt for {Email}", request.Email);
        var result = await mediator.Send(new RegisterUserCommand(
            request.FirstName, request.LastName, request.Email, request.Password, request.InviteToken), ct);
        return result.IsSuccess ? Ok(new { id = result.Value }) : BadRequest(result.Error);
    }

    [HttpGet("email-available")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckEmailAvailable([FromQuery] string email, CancellationToken ct)
    {
        var result = await mediator.Send(new CheckEmailAvailableQuery(email), ct);
        return result.IsSuccess ? Ok(new { available = result.Value }) : BadRequest(result.Error);
    }

    // ── Email-based auth flows ─────────────────────────────────────────────

    [HttpGet("login-from-email/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginFromEmail(string token, [FromQuery] string? redirectPage, CancellationToken ct)
    {
        logger.LogInformation("Magic-link login attempt with token {Token}", token[..Math.Min(8, token.Length)]);
        var result = await mediator.Send(new GetUserByEmailTokenQuery(token), ct);
        if (!result.IsSuccess || result.Value is null)
            return Redirect("/login?error=invalid_token");

        var auth = result.Value;
        var jwt = IssueJwt(auth.Email, auth.Roles, [
            new("idContext", auth.ContextId.ToString()),
            new("idWebsite", auth.WebsiteId.ToString())
        ]);
        return Redirect($"{redirectPage ?? "/Dashboard"}?token={jwt}");
    }

    [HttpGet("email-confirmation/{packageType}/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> EmailConfirmed(string packageType, string token, CancellationToken ct)
    {
        var idResult = await mediator.Send(new GetUserIdFromEncryptedTokenQuery(token), ct);
        if (!idResult.IsSuccess || idResult.Value is null)
            return Redirect("/login?error=invalid_token");

        await mediator.Send(new ConfirmEmailCommand(idResult.Value.Value, packageType), ct);
        return Redirect("/Dashboard");
    }

    [HttpGet("new-email-confirmation/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> NewEmailConfirmed(string token, CancellationToken ct)
    {
        var idResult = await mediator.Send(new GetUserIdFromEncryptedTokenQuery(token), ct);
        if (!idResult.IsSuccess || idResult.Value is null)
            return Redirect("/login?error=invalid_token");

        await mediator.Send(new ConfirmNewEmailCommand(idResult.Value.Value), ct);
        return Redirect("/Dashboard");
    }

    [HttpGet("data-link-not-completed/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> DataLinkNotCompleted(string token, CancellationToken ct)
    {
        var idResult = await mediator.Send(new GetUserIdFromEncryptedTokenQuery(token), ct);
        if (!idResult.IsSuccess || idResult.Value is null)
            return Redirect("/login?error=invalid_token");

        await mediator.Send(new CloseDataLinkCommand(idResult.Value.Value), ct);
        return Redirect("/Dashboard");
    }

    // ── Password reset ─────────────────────────────────────────────────────

    [HttpGet("reset-password/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidateResetToken(string token, CancellationToken ct)
    {
        var result = await mediator.Send(new ValidateResetTokenQuery(token), ct);
        if (!result.IsSuccess || result.Value is null)
            return Ok(new { valid = false, email = string.Empty });
        return Ok(new { valid = result.Value.IsValid, email = result.Value.Email });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestPasswordReset([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RequestPasswordResetCommand(request.Email), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("reset-password/complete")]
    [AllowAnonymous]
    public async Task<IActionResult> CompletePasswordReset([FromBody] CompleteResetRequest request, CancellationToken ct)
    {
        if (request.NewPassword != request.ConfirmPassword)
            return BadRequest(new { message = "Passwords do not match." });

        var result = await mediator.Send(
            new CompletePasswordResetCommand(request.Token, request.Email, request.NewPassword), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("send-login-email")]
    [AllowAnonymous]
    public async Task<IActionResult> SendLoginFromEmail([FromBody] SendLoginEmailRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new SendLoginEmailCommand(request.Email), ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    // ── Impersonation ──────────────────────────────────────────────────────

    [HttpGet("impersonate/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> Impersonate(string token, [FromQuery] string? redirectPage, CancellationToken ct)
    {
        logger.LogInformation("Impersonation attempt with token {Token}", token[..Math.Min(8, token.Length)]);
        var result = await mediator.Send(new GetUserByImpersonateTokenQuery(token), ct);
        if (!result.IsSuccess || result.Value is null)
            return Redirect("/login?error=invalid_token");

        var auth = result.Value;
        var jwt = IssueJwt(auth.Email, auth.Roles, [
            new("idContext", auth.ContextId.ToString()),
            new("idWebsite", auth.WebsiteId.ToString())
        ]);
        return Redirect($"{redirectPage ?? "/Dashboard"}?token={jwt}");
    }

    // ── SSO — external providers ──────────────────────────────────────────

    [HttpGet("sso/{provider}")]
    [Authorize]
    public async Task<IActionResult> SsoRedirect(string provider, CancellationToken ct)
    {
        logger.LogInformation("SSO redirect to {Provider} for {User}", provider, User.Identity?.Name);
        var result = await mediator.Send(new GetSsoRedirectUrlQuery(currentUser.UserId, provider), ct);
        if (!result.IsSuccess || string.IsNullOrEmpty(result.Value))
            return BadRequest(new { message = $"SSO provider '{provider}' not configured." });
        return Redirect(result.Value);
    }

    // ── OAuth — Google, Office365, BuySide ────────────────────────────────

    [HttpGet("oauth/{provider}")]
    [AllowAnonymous]
    public async Task<IActionResult> OAuthLogin(string provider, CancellationToken ct)
    {
        logger.LogInformation("OAuth login initiated for provider {Provider}", provider);
        return Challenge();
    }

    // ── Agent onboarding from marketing email ─────────────────────────────

    [HttpGet("create-agent-from-email/{token}")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateAgentFromMarketingEmail(
        string token, [FromQuery] string? redirectPage, CancellationToken ct)
    {
        logger.LogInformation("Agent creation from marketing email, token {Token}", token[..Math.Min(8, token.Length)]);
        var idResult = await mediator.Send(new GetUserIdFromEncryptedTokenQuery(token), ct);
        if (!idResult.IsSuccess || idResult.Value is null)
            return Redirect("/login?error=invalid_token");
        return Redirect(redirectPage ?? "/Dashboard");
    }

    // ── helpers ────────────────────────────────────────────────────────────

    private string IssueJwt(string email, string[] roles, IEnumerable<Claim>? extraClaims = null)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOpts.Value.Secret));
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,   email),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        if (extraClaims is not null) claims.AddRange(extraClaims);
        var token = new JwtSecurityToken(
            issuer:   jwtOpts.Value.Issuer,
            audience: jwtOpts.Value.Audience,
            claims:   claims,
            expires:  DateTime.UtcNow.AddMinutes(jwtOpts.Value.ExpiryMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public sealed record LoginRequest(string Email, string Password);
public sealed record RegisterRequest(string FirstName, string LastName, string Email, string Password, string? InviteToken);
public sealed record ResetPasswordRequest(string Email);
public sealed record CompleteResetRequest(string Token, string Email, string NewPassword, string ConfirmPassword);
public sealed record SendLoginEmailRequest(string Email);
