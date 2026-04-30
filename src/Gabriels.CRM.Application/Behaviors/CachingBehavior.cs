using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Gabriels.CRM.Application.Behaviors;

/// <summary>
/// Replaces AsyncCachingInterceptor (Castle DynamicProxy) from the legacy Common project.
/// CRITICAL FIX: Legacy cache had NO TTL (HttpRuntime.Cache.NoAbsoluteExpiration).
/// This implementation adds explicit TTL via ICacheable.CacheDuration.
/// Uses .NET 9 HybridCache (L1 memory + L2 Redis).
/// Tags enable targeted invalidation via InvalidationBehavior after mutations.
/// </summary>
public sealed class CachingBehavior<TRequest, TResponse>(
    HybridCache hybridCache,
    ILogger<CachingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (request is IBypassCache || request is not ICacheable cacheable)
            return await next(ct);

        var cacheKey = BuildCacheKey(request);

        logger.LogDebug("Cache lookup for key: {CacheKey}", cacheKey);

        return await hybridCache.GetOrCreateAsync<TResponse>(
            cacheKey,
            async cancel => await next(cancel),
            new HybridCacheEntryOptions
            {
                Expiration = cacheable.CacheDuration,
                LocalCacheExpiration = cacheable.LocalCacheDuration ?? cacheable.CacheDuration
            },
            tags: cacheable.Tags,
            cancellationToken: ct);
    }

    // Short key: "{TypeShortName}:{first 16 hex chars of SHA256(json)}"
    // Stays human-readable in Redis while keeping a fixed, predictable length regardless of param count.
    private static string BuildCacheKey(TRequest request)
    {
        var typeName = typeof(TRequest).Name;
        try
        {
            var json = JsonSerializer.Serialize(request);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
            return $"{typeName}:{Convert.ToHexString(hash)[..16].ToLowerInvariant()}";
        }
        catch
        {
            return typeName;
        }
    }
}

/// <summary>Marker interface for requests whose results should be cached via HybridCache.</summary>
public interface ICacheable
{
    TimeSpan CacheDuration { get; }
    TimeSpan? LocalCacheDuration { get; }
    IReadOnlyList<string> Tags { get; }
}

/// <summary>Marker interface to bypass caching for a specific request instance.</summary>
public interface IBypassCache { }

/// <summary>
/// Marker interface for commands that should invalidate related cache entries after execution.
/// InvalidationBehavior calls HybridCache.RemoveByTagAsync for each tag after the handler succeeds.
/// </summary>
public interface ICacheInvalidator
{
    IReadOnlyList<string> InvalidationTags { get; }
}
