using Dapper;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class SyncTokenRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : ISyncTokenRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<string?> GetTokenAsync(int idAppUser, int syncProviderType, int syncType, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "usp_CRM_GetSyncToken",
            new { IdAppUser = idAppUser, SyncProviderType = syncProviderType, SyncType = syncType },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveTokenAsync(int idAppUser, int syncProviderType, int syncType, string? token, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveSyncToken",
            new { IdAppUser = idAppUser, SyncProviderType = syncProviderType, SyncType = syncType, Token = token },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
