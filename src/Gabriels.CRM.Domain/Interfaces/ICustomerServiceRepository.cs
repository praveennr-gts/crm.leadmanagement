using Gabriels.CRM.Domain.Entities.CustomerService;

namespace Gabriels.CRM.Domain.Interfaces;

public interface ICustomerServiceRepository
{
    Task<string?> GetReportUrlAsync(int idWebsite, CancellationToken ct = default);
    Task<IReadOnlyList<Tooltip>> GetAllTooltipsAsync(int idWebsite, CancellationToken ct = default);
    Task<Tooltip?> GetTooltipAsync(string key, int idWebsite, CancellationToken ct = default);
}
