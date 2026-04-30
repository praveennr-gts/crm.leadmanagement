using Dapper;
using Gabriels.CRM.Domain.Entities.Reports;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Infrastructure.Data;
using System.Data;

namespace Gabriels.CRM.Infrastructure.Data.Repositories;

internal sealed class ReportsRepository(IDbConnectionFactory db) : IReportsRepository
{
    public async Task<IReadOnlyList<Report>> GetAllAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<Report>(new CommandDefinition(
            "usp_CRM_GetReports",
            new { IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<Report?> GetByIdAsync(int idReport, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<Report>(new CommandDefinition(
            "usp_CRM_GetReportById",
            new { IdReport = idReport, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ReportWidgetConfiguration>> GetWidgetConfigurationsAsync(int idReport, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ReportWidgetConfiguration>(new CommandDefinition(
            "usp_CRM_GetReportWidgetConfigurations",
            new { IdReport = idReport },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<ReportResult> RunReportAsync(int idReport, string? filtersJson, int pageSize, int page, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<ReportResult>(new CommandDefinition(
            "usp_CRM_RunReport",
            new { IdReport = idReport, FiltersJson = filtersJson, PageSize = pageSize, Page = page, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct)) ?? new ReportResult();
    }

    public async Task RunReportActionAsync(int idReport, string actionName, string? parametersJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_RunReportAction",
            new { IdReport = idReport, ActionName = actionName, ParametersJson = parametersJson, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<IReadOnlyList<ReportWidgetConfiguration>> GetAllWidgetConfigurationsAsync(int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        var result = await conn.QueryAsync<ReportWidgetConfiguration>(new CommandDefinition(
            "usp_CRM_GetWidgetsConfigurations",
            new { IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
        return result.AsList();
    }

    public async Task<WidgetData> GetWidgetDataAsync(int idWidget, string? paramsJson, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        return await conn.QueryFirstOrDefaultAsync<WidgetData>(new CommandDefinition(
            "usp_CRM_GetWidgetData",
            new { IdWidget = idWidget, ParamsJson = paramsJson, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct)) ?? new WidgetData { IdWidget = idWidget };
    }

    public async Task LogTemplateEventAsync(int idTemplate, string eventType, int? idContact, int idAppUser, int idWebsite, CancellationToken ct)
    {
        using var conn = db.CreateCrmConnection();
        await conn.ExecuteAsync(new CommandDefinition(
            "usp_CRM_LogTemplateEvent",
            new { IdTemplate = idTemplate, EventType = eventType, IdContact = idContact, IdAppUser = idAppUser, IdWebsite = idWebsite },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}

