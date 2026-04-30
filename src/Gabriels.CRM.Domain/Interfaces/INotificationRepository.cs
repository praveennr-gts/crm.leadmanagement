using Gabriels.CRM.Domain.Entities.Notifications;

namespace Gabriels.CRM.Domain.Interfaces;

public interface INotificationRepository
{
    Task<IReadOnlyList<LeadRoutingNotification>> GetLeadRoutingNotificationsAsync(int idAppUser, CancellationToken ct = default);
    Task AcknowledgeLeadRoutingAsync(int idRouting, int idAppUser, CancellationToken ct = default);
    Task AddEmailNotificationAsync(int idContact, string idAgent, string? message, CancellationToken ct = default);
}
