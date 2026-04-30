namespace Gabriels.CRM.Domain.Interfaces;

public interface IUnsubscribeRepository
{
    Task UnsubscribeAsync(string validationGuid, CancellationToken ct = default);
}
