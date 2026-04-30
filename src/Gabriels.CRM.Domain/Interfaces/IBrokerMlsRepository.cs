using Gabriels.CRM.Domain.Entities.Account;

namespace Gabriels.CRM.Domain.Interfaces;

public interface IBrokerMlsRepository
{
    Task AddMlsAsync(int idMls, string mlsName, bool isNewMls, int idWebsite, CancellationToken ct = default);
    Task DeleteMlsAsync(int idMls, CancellationToken ct = default);
    Task SetMlsActiveStatusAsync(int idMls, bool isActive, CancellationToken ct = default);
    Task ApproveMlsAsync(string adminApiUrl, int idWebsite, int idMls, CancellationToken ct = default);
    Task<IReadOnlyList<MlsBoard>> GetMlsWithoutSelectedOfficesAsync(int idWebsite, CancellationToken ct = default);
    Task AddMlsOfficeAsync(int idMls, int[] idOffices, CancellationToken ct = default);
    Task DeleteMlsOfficeAsync(int idOffice, CancellationToken ct = default);
    Task UpdateMlsOfficeAsync(int idMls, int idOffice, string? officeStatus, CancellationToken ct = default);
    Task UpdateMlsOfficeStatusAsync(int idOffice, string officeStatus, CancellationToken ct = default);
}
