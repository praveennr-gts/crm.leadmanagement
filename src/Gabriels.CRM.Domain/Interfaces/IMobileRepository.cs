namespace Gabriels.CRM.Domain.Interfaces;

public interface IMobileRepository
{
    Task RegisterAsync(string deviceToken, string platform, int idAppUser, int idWebsite, CancellationToken ct = default);
    Task UnregisterAsync(string deviceToken, int idAppUser, CancellationToken ct = default);
}
