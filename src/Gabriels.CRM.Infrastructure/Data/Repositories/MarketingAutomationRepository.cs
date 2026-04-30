using Dapper;
using Gabriels.CRM.Domain.Entities.Dashboard;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

public sealed class MarketingAutomationRepository(
    IDbConnectionFactory connectionFactory,
    IOptions<CrmOptions> opts) : IMarketingAutomationRepository
{
    private readonly int _timeout = opts.Value.SqlTimeout;

    public async Task<MarketingAutomationSettings?> GetSettingsAsync(int idAppUser, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<MarketingAutomationSettings>(new CommandDefinition(
            "usp_CRM_GetMkAutomationSettings",
            new { IdAppUser = idAppUser },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }

    public async Task SaveSettingsAsync(int idAppUser, string settingsJson, CancellationToken ct = default)
    {
        using var conn = connectionFactory.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_SaveMkAutomationSettings",
            new { IdAppUser = idAppUser, SettingsJson = settingsJson },
            commandType: System.Data.CommandType.StoredProcedure,
            commandTimeout: _timeout,
            cancellationToken: ct));
    }
}
