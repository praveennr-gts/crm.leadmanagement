using Dapper;
using Gabriels.CRM.Domain.Entities.Account;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class BrokerMlsRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IBrokerMlsRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task AddMlsAsync(int idMls, string mlsName, bool isNewMls, int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddMls",
            new
            {
                IdMls = idMls,
                MlsName = mlsName,
                IsNewMls = isNewMls,
                IdWebsite = idWebsite
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteMlsAsync(int idMls, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteMls",
            new { IdMls = idMls },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SetMlsActiveStatusAsync(int idMls, bool isActive, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SetMlsActiveStatus",
            new { IdMls = idMls, IsActive = isActive },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task ApproveMlsAsync(string adminApiUrl, int idWebsite, int idMls, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_ApproveMls",
            new
            {
                AdminApiUrl = adminApiUrl,
                IdWebsite = idWebsite,
                IdMls = idMls
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<MlsBoard>> GetMlsWithoutSelectedOfficesAsync(int idWebsite, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        var results = await conn.QueryAsync<MlsBoard>(new CommandDefinition(
            "usp_CRM_GetMlsWithoutSelectedOffices",
            new { IdWebsite = idWebsite },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
        return results.ToList().AsReadOnly();
    }

    public async Task AddMlsOfficeAsync(int idMls, int[] idOffices, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_AddMlsOffice",
            new
            {
                IdMls = idMls,
                IdOffices = string.Join(",", idOffices)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task DeleteMlsOfficeAsync(int idOffice, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_DeleteMlsOffice",
            new { IdOffice = idOffice },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateMlsOfficeAsync(int idMls, int idOffice, string? officeStatus, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateMlsOffice",
            new
            {
                IdMls = idMls,
                IdOffice = idOffice,
                OfficeStatus = officeStatus
            },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task UpdateMlsOfficeStatusAsync(int idOffice, string officeStatus, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateMlsOfficeStatus",
            new { IdOffice = idOffice, OfficeStatus = officeStatus },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
