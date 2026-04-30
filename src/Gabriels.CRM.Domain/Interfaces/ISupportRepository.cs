using Gabriels.CRM.Domain.Entities.Support;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ISupportRepository
{
    Task<string?> GetConfigurationAsync(CancellationToken ct = default);
    Task SetConfigurationAsync(string configJson, CancellationToken ct = default);
    Task<IReadOnlyList<SupportTicket>> GetTicketsAsync(CancellationToken ct = default);
    Task<SupportTicket?> GetTicketByIdAsync(int idTicket, CancellationToken ct = default);
    Task<IReadOnlyList<SupportTicket>> SearchTicketsAsync(string? term, CancellationToken ct = default);
    Task<int> CreateTicketAsync(SupportTicket ticket, CancellationToken ct = default);
    Task UpdateTicketAsync(SupportTicket ticket, CancellationToken ct = default);
    Task ConfirmServiceAsync(int idTicket, CancellationToken ct = default);
    Task<int> AddCommentAsync(int idTicket, string comment, CancellationToken ct = default);
    Task DeleteCommentAsync(int idTicket, int idComment, CancellationToken ct = default);
    Task DeleteAttachmentAsync(int idTicket, int idAttachment, CancellationToken ct = default);
    Task<IReadOnlyList<SupportMember>> GetSupportMembersAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RoundRobinUser>> GetRoundRobinUsersAsync(CancellationToken ct = default);
    Task SaveRoundRobinUsersAsync(string usersJson, CancellationToken ct = default);
    Task<IReadOnlyList<LoginToken>> GetLoginTokensAsync(CancellationToken ct = default);
    Task RequestSslProvisioningAsync(string domain, int idWebsite, CancellationToken ct = default);
    Task<SslTicketStatus?> GetSslTicketStatusAsync(int idTicket, CancellationToken ct = default);
}
