using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Behaviors;

/// <summary>
/// Invalidates Redis cache entries after a successful mutating command.
/// Runs AFTER TransactionBehavior commits so cache is never cleared before the DB write is durable.
/// Pipeline order (outer→inner): ... → Caching → InvalidationBehavior → Transaction → Handler
/// Return path  (inner→outer):   Handler → Transaction (commit) → InvalidationBehavior (clear tags) → Caching
///
/// Exception safety: if next() throws, the exception propagates immediately past this behavior —
/// the invalidation block is never reached, so cache is NOT cleared on a failed command.
/// </summary>
public sealed class InvalidationBehavior<TRequest, TResponse>(
    HybridCache hybridCache,
    ILogger<InvalidationBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var response = await next(ct);

        if (request is ICacheInvalidator invalidator)
        {
            foreach (var tag in invalidator.InvalidationTags)
            {
                logger.LogDebug("Invalidating cache tag: {Tag}", tag);
                await hybridCache.RemoveByTagAsync(tag, ct);
            }
        }

        return response;
    }
}
