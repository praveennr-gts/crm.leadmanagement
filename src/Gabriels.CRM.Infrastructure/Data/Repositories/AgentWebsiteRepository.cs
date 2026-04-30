using Dapper;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class AgentWebsiteRepository(IDbConnectionFactory db) : IAgentWebsiteRepository
{
    public async Task<bool> IsPublishButtonEnabledAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<bool>(new CommandDefinition(
            "usp_CRM_IsAgentPublishButtonEnabled",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<bool> IsPurchaseButtonEnabledAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<bool>(new CommandDefinition(
            "usp_CRM_IsAgentPurchaseButtonEnabled",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task PublishAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_PublishAgentWebsite",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<DateTime?> GetLastPublishDateAsync(int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<DateTime?>(new CommandDefinition(
            "usp_CRM_GetAgentLastPublishDate",
            new { IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

