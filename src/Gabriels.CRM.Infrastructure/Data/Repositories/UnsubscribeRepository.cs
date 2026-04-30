using Dapper;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class UnsubscribeRepository(IDbConnectionFactory db) : IUnsubscribeRepository
{
    public async Task UnsubscribeAsync(string validationGuid, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UnsubscribeCampaignEmail",
            new { ValidationGuid = validationGuid },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

