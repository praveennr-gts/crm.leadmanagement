using Dapper;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class MobileRepository(IDbConnectionFactory db) : IMobileRepository
{
    public async Task RegisterAsync(string deviceToken, string platform, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RegisterPushNotification",
            new { DeviceToken = deviceToken, Platform = platform, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task UnregisterAsync(string deviceToken, int idAppUser, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UnRegisterPushNotification",
            new { DeviceToken = deviceToken, IdAppUser = idAppUser },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

