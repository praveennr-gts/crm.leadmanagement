using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Gabriels.CRM.Shared.ContextProviders;

/// <summary>
/// Replaces IApplicationUserProvider.GetApplicationUser() from the legacy project.
/// Reads claims from IHttpContextAccessor — replaces HttpContext.Current pattern.
/// </summary>
public sealed class CurrentUserProvider(IHttpContextAccessor httpContextAccessor) : ICurrentUserProvider
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int UserId => int.TryParse(
        Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

    public string Username => Principal?.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;

    public string Email => Principal?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

    public int WebsiteId => int.TryParse(
        Principal?.FindFirst("website_id")?.Value, out var id) ? id : 0;

    public int ContextId => int.TryParse(
        Principal?.FindFirst("context_id")?.Value, out var id) ? id : 0;

    public IReadOnlyList<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList() ?? [];
}
