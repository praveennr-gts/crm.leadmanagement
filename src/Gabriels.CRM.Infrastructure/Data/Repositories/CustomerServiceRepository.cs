using Dapper;
using Gabriels.CRM.Domain.Entities.CustomerService;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class CustomerServiceRepository(IDbConnectionFactory db) : ICustomerServiceRepository
{
    public async Task<string?> GetReportUrlAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "usp_CRM_GetEnvironmentVariable",
            new { IdWebsite = idWebsite, VariableName = "CustomerServiceReportUrl" },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Tooltip>> GetAllTooltipsAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<Tooltip>(new CommandDefinition(
            "usp_CRM_GetAllTooltips",
            new { IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<Tooltip?> GetTooltipAsync(string key, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Tooltip>(new CommandDefinition(
            "usp_CRM_GetTooltip",
            new { Key = key, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

