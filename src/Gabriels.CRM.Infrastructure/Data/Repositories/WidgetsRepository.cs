using Dapper;
using Gabriels.CRM.Domain.Entities.Widgets;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class WidgetsRepository(IDbConnectionFactory db) : IWidgetsRepository
{
    public async Task<IReadOnlyList<CustomWidget>> GetConfigurationsAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<CustomWidget>(new CommandDefinition(
            "usp_CRM_GetCustomWidgetConfigurations",
            new { IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<CustomWidgetTemplate?> GetByIdAsync(int idWidgetTemplate, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<CustomWidgetTemplate>(new CommandDefinition(
            "usp_CRM_GetCustomWidgetByIdWidgetTemplate",
            new { IdWidgetTemplate = idWidgetTemplate, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task UpdateAsync(int idWidget, int idWebsite, string widgetJson, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_UpdateCustomWidget",
            new { IdWidget = idWidget, IdWebsite = idWebsite, WidgetJson = widgetJson },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

