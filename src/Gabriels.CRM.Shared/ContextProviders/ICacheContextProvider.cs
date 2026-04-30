namespace Gabriels.CRM.Shared.ContextProviders;

/// <summary>Replaces the legacy DynamicDataProviderFactory cache context — backed by IMemoryCache with explicit TTL.</summary>
public interface ICacheContextProvider
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan? slidingExpiration = null, TimeSpan? absoluteExpiration = null);
    void Remove(string key);
    bool TryGetValue<T>(string key, out T? value);
}
