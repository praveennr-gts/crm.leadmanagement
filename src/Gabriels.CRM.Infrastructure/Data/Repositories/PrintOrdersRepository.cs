using Dapper;
using Gabriels.CRM.Domain.Entities.PrintOrders;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class PrintOrdersRepository(IDbConnectionFactory db) : IPrintOrdersRepository
{
    public async Task<IReadOnlyList<PrintOrder>> GetOrdersAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<PrintOrder>(new CommandDefinition(
            "usp_CRM_GetPrintOrders",
            new { IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task UpdateStatusAsync(int idOrder, int status, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdatePrintOrderStatus",
            new { IdOrder = idOrder, Status = status },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

