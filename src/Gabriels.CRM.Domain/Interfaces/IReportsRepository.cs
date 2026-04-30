using Gabriels.CRM.Domain.Entities.Reports;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IReportsRepository
{
    Task<IReadOnlyList<Report>> GetAllAsync(int idWebsite, CancellationToken ct = default);
    Task<Report?> GetByIdAsync(int idReport, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ReportWidgetConfiguration>> GetWidgetConfigurationsAsync(int idReport, CancellationToken ct = default);
    Task<ReportResult> RunReportAsync(int idReport, string? filtersJson, int pageSize, int page, int idWebsite, CancellationToken ct = default);
    Task RunReportActionAsync(int idReport, string actionName, string? parametersJson, int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<ReportWidgetConfiguration>> GetAllWidgetConfigurationsAsync(int idWebsite, CancellationToken ct = default);
    Task<WidgetData> GetWidgetDataAsync(int idWidget, string? paramsJson, int idWebsite, CancellationToken ct = default);
    Task LogTemplateEventAsync(int idTemplate, string eventType, int? idContact, int idAppUser, int idWebsite, CancellationToken ct = default);
}
