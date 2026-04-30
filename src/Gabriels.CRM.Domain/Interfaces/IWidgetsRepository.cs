using Gabriels.CRM.Domain.Entities.Widgets;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IWidgetsRepository
{
    Task<IReadOnlyList<CustomWidget>> GetConfigurationsAsync(int idWebsite, CancellationToken ct = default);
    Task<CustomWidgetTemplate?> GetByIdAsync(int idWidgetTemplate, int idWebsite, CancellationToken ct = default);
    Task UpdateAsync(int idWidget, int idWebsite, string widgetJson, CancellationToken ct = default);
}
