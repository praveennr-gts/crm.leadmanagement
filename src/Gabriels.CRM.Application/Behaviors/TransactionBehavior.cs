using Gabriels.CRM.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Behaviors;

/// <summary>
/// Wraps write commands in a database transaction.
/// New behavior (not in legacy code) — provides ACID guarantees for multi-step commands.
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse>(
    IDbTransactionScope transactionScope,
    ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (request is not ITransactional)
            return await next();

        logger.LogDebug("Beginning transaction for {RequestName}", typeof(TRequest).Name);

        await using var scope = await transactionScope.BeginAsync(ct);
        try
        {
            var response = await next();
            await scope.CommitAsync(ct);
            logger.LogDebug("Transaction committed for {RequestName}", typeof(TRequest).Name);
            return response;
        }
        catch
        {
            await scope.RollbackAsync(ct);
            logger.LogWarning("Transaction rolled back for {RequestName}", typeof(TRequest).Name);
            throw;
        }
    }
}

