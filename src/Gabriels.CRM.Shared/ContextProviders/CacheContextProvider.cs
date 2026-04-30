using Microsoft.Extensions.Caching.Memory;

namespace Gabriels.CRM.Shared.ContextProviders;

/// <summary>
/// Replaces HttpRuntime.Cache / CacheContextSetter from the legacy project.
/// Key fix: adds explicit TTL (legacy had NO expiration — memory leak risk).
/// Default: 5 minutes sliding window.
/// </summary>
public sealed class CacheContextProvider(IMemoryCache cache) : ICacheContextProvider
{
    private static readonly TimeSpan DefaultSlidingExpiration = TimeSpan.FromMinutes(5);

    public T? Get<T>(string key)
    {
        cache.TryGetValue<T>(key, out var value);
        return value;
    }

    public void Set<T>(string key, T value, TimeSpan? slidingExpiration = null, TimeSpan? absoluteExpiration = null)
    {
        var options = new MemoryCacheEntryOptions();
        if (absoluteExpiration.HasValue)
            options.AbsoluteExpirationRelativeToNow = absoluteExpiration;
        else
            options.SlidingExpiration = slidingExpiration ?? DefaultSlidingExpiration;

        cache.Set(key, value, options);
    }

    public void Remove(string key) => cache.Remove(key);

    public bool TryGetValue<T>(string key, out T? value) => cache.TryGetValue(key, out value);
}
