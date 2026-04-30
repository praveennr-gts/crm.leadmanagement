namespace Gabriels.CRM.Domain.Interfaces;

public interface ITransactional { }

public interface IDbTransactionScope : IAsyncDisposable
{
    Task<IDbTransactionScope> BeginAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}
