using Dapper;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class BrokerMiscRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IBrokerMiscRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<IReadOnlyList<BrokerOffice>> GetOfficesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<BrokerOffice>(new CommandDefinition(
            "usp_CRM_GetBrokerOffices",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> AddOfficeAsync(BrokerOffice office, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_AddBrokerOffice",
            new
            {
                IdWebsite = idWebsite,
                office.Name,
                office.Address,
                office.City,
                office.State,
                office.Zip,
                office.Phone,
                office.Latitude,
                office.Longitude
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateOfficeAsync(BrokerOffice office, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateBrokerOffice",
            new
            {
                office.IdOffice,
                office.Name,
                office.Address,
                office.City,
                office.State,
                office.Zip,
                office.Phone,
                office.Latitude,
                office.Longitude
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteOfficeAsync(int idOffice, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteBrokerOffice",
            new { IdOffice = idOffice },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<BrokerAnnouncement>> GetAnnouncementsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<BrokerAnnouncement>(new CommandDefinition(
            "usp_CRM_GetBrokerAnnouncements",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> CreateAnnouncementAsync(BrokerAnnouncement announcement, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_CreateBrokerAnnouncement",
            new
            {
                IdWebsite = idWebsite,
                announcement.Title,
                announcement.Body,
                ExpiresOn = announcement.ExpiresOn?.ToString("yyyy-MM-dd")
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteAnnouncementAsync(int idAnnouncement, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteBrokerAnnouncement",
            new { IdAnnouncement = idAnnouncement },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<BrokerDocument>> GetDocumentsAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<BrokerDocument>(new CommandDefinition(
            "usp_CRM_GetBrokerDocuments",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task<int> UploadDocumentAsync(BrokerDocument document, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            "usp_CRM_UploadBrokerDocument",
            new
            {
                IdWebsite = idWebsite,
                document.Title,
                document.Category,
                document.FileUrl
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteDocumentAsync(int idDocument, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteBrokerDocument",
            new { IdDocument = idDocument },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SendBulkEmailAsync(string subject, string htmlBody, string[]? toRoles, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SendBrokerBulkEmail",
            new
            {
                IdWebsite = idWebsite,
                Subject = subject,
                HtmlBody = htmlBody,
                ToRoles = toRoles != null ? string.Join(",", toRoles) : null
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
