using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Gabriels.CRM.Api.Hubs;

/// <summary>
/// Replaces NotificationsHub from the legacy LeadManagement (SignalR 2.4.1).
/// Same hub contract — only the NuGet package changes (built into ASP.NET Core).
/// Client-side JavaScript API is identical: no frontend changes needed.
/// </summary>
[Authorize]
public sealed class NotificationsHub : Hub
{
    public async Task SendNotification(string userId, string message, string type) =>
        await Clients.User(userId).SendAsync("ReceiveNotification", new
        {
            Message = message,
            Type = type,
            Timestamp = DateTimeOffset.UtcNow
        });

    public async Task BroadcastToContext(int contextId, string message, string type) =>
        await Clients.Group($"context_{contextId}").SendAsync("ReceiveNotification", new
        {
            Message = message,
            Type = type,
            Timestamp = DateTimeOffset.UtcNow
        });

    public override async Task OnConnectedAsync()
    {
        var contextId = Context.User?.FindFirst("context_id")?.Value;
        if (!string.IsNullOrEmpty(contextId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"context_{contextId}");

        await base.OnConnectedAsync();
    }
}
