using System.Data;
using Gabriels.CRM.Domain.Interfaces;

namespace Gabriels.CRM.Infrastructure.Data;

public sealed class SqlTransactionScope(IDbConnectionFactory factory) : IDbTransactionScope
{
    private IDbTransaction? _transaction;
    private IDbConnection? _connection;

    public Task<IDbTransactionScope> BeginAsync(CancellationToken ct = default)
    {
        _connection = factory.CreateCrmConnection();
        _connection.Open();
        _transaction = _connection.BeginTransaction();
        return Task.FromResult<IDbTransactionScope>(this);
    }

    public Task CommitAsync(CancellationToken ct = default)
    {
        _transaction?.Commit();
        return Task.CompletedTask;
    }

    public Task RollbackAsync(CancellationToken ct = default)
    {
        _transaction?.Rollback();
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync()
    {
        _transaction?.Dispose();
        _connection?.Dispose();
        return ValueTask.CompletedTask;
    }
}
