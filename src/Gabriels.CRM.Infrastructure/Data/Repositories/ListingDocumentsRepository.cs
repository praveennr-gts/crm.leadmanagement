using Dapper;
using Gabriels.CRM.Domain.Entities.ListingDocuments;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class ListingDocumentsRepository(IDbConnectionFactory db) : IListingDocumentsRepository
{
    public async Task<IReadOnlyList<ListingDocument>> GetDocumentsAsync(int? idListing, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ListingDocument>(new CommandDefinition("usp_CRM_GetListingDocuments",
            new { IdListing = idListing, IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<IReadOnlyList<ListingDocumentType>> GetDocumentTypesAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ListingDocumentType>(new CommandDefinition("usp_CRM_GetListingDocumentTypes",
            new { IdWebsite = idWebsite }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return result.AsList();
    }

    public async Task<int> AddDocumentAsync(int idListing, int idDocumentType, string? name, string? url, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<int>(new CommandDefinition("usp_CRM_AddListingDocument",
            new { IdListing = idListing, IdDocumentType = idDocumentType, Name = name, Url = url, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task UpdateDocumentAsync(int idDocument, int idDocumentType, string? name, string? url, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_UpdateListingDocument",
            new { IdDocument = idDocument, IdDocumentType = idDocumentType, Name = name, Url = url },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteDocumentAsync(int idDocument, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteListingDocument",
            new { IdDocument = idDocument }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteEmailTemplateAsync(int idListing, int idEmailTemplate, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteListingEmailTemplate",
            new { IdListing = idListing, IdEmailTemplate = idEmailTemplate }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task DeleteMkAutomationDocumentsAsync(int idListing, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_DeleteMkAutomationListingDocuments",
            new { IdListing = idListing }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task CloneAqTaskAsync(int idDocument, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_CloneApprovalTask",
            new { IdDocument = idDocument, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task AddApprovalTaskPrintAsync(int idDocument, string requestJson, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition("usp_CRM_AddApprovalTaskPrint",
            new { IdDocument = idDocument, RequestJson = requestJson, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<XpressDocsSession?> InitiateXpressDocsPrintOrderAsync(int idListing, int idDocument, string? options, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<XpressDocsSession>(new CommandDefinition("usp_CRM_InitiateXpressDocsPrintOrder",
            new { IdListing = idListing, IdDocument = idDocument, Options = options, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<string?> ConnectToMyMarketingMattersAsync(int idWebsite, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition("usp_CRM_ConnectToMyMarketingMatters",
            new { IdWebsite = idWebsite, IdAppUser = idAppUser }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
