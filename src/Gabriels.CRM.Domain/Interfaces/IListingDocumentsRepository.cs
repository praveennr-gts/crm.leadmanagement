using Gabriels.CRM.Domain.Entities.ListingDocuments;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IListingDocumentsRepository
{
    Task<IReadOnlyList<ListingDocument>> GetDocumentsAsync(int? idListing, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ListingDocumentType>> GetDocumentTypesAsync(int idWebsite, CancellationToken ct = default);
    Task<int> AddDocumentAsync(int idListing, int idDocumentType, string? name, string? url, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UpdateDocumentAsync(int idDocument, int idDocumentType, string? name, string? url, CancellationToken ct = default);
    Task DeleteDocumentAsync(int idDocument, CancellationToken ct = default);
    Task DeleteEmailTemplateAsync(int idListing, int idEmailTemplate, CancellationToken ct = default);
    Task DeleteMkAutomationDocumentsAsync(int idListing, CancellationToken ct = default);
    Task CloneAqTaskAsync(int idDocument, int idAppUser, CancellationToken ct = default);
    Task AddApprovalTaskPrintAsync(int idDocument, string requestJson, int idAppUser, CancellationToken ct = default);
    Task<XpressDocsSession?> InitiateXpressDocsPrintOrderAsync(int idListing, int idDocument, string? options, int idWebsite, CancellationToken ct = default);
    Task<string?> ConnectToMyMarketingMattersAsync(int idWebsite, int idAppUser, CancellationToken ct = default);
}
