using Gabriels.CRM.Domain.Entities.PrintOrders;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IPrintOrdersRepository
{
    Task<IReadOnlyList<PrintOrder>> GetOrdersAsync(int idWebsite, CancellationToken ct = default);
    Task UpdateStatusAsync(int idOrder, int status, CancellationToken ct = default);
}
