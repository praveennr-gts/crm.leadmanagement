using Gabriels.CRM.Domain.Entities.Account;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IBrokerMiscRepository
{
    Task<IReadOnlyList<BrokerOffice>> GetOfficesAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddOfficeAsync(BrokerOffice office, int idWebsite, CancellationToken ct = default);
    Task UpdateOfficeAsync(BrokerOffice office, CancellationToken ct = default);
    Task DeleteOfficeAsync(int idOffice, CancellationToken ct = default);
    Task<IReadOnlyList<BrokerAnnouncement>> GetAnnouncementsAsync(int idWebsite, CancellationToken ct = default);
    Task<int> CreateAnnouncementAsync(BrokerAnnouncement announcement, int idWebsite, CancellationToken ct = default);
    Task DeleteAnnouncementAsync(int idAnnouncement, CancellationToken ct = default);
    Task<IReadOnlyList<BrokerDocument>> GetDocumentsAsync(int idWebsite, CancellationToken ct = default);
    Task<int> UploadDocumentAsync(BrokerDocument document, int idWebsite, CancellationToken ct = default);
    Task DeleteDocumentAsync(int idDocument, CancellationToken ct = default);
    Task SendBulkEmailAsync(string subject, string htmlBody, string[]? toRoles, int idWebsite, CancellationToken ct = default);
}
