using Gabriels.CRM.Shared.Results;

namespace Gabriels.CRM.Shared.Extensions;

public static class QueryableExtensions
{
    public static PagedResult<T> ToPagedResult<T>(this IEnumerable<T> source, int page, int pageSize)
    {
        var list = source.ToList();
        var total = list.Count;
        var items = list.Skip((page - 1) * pageSize).Take(pageSize);
        return PagedResult<T>.Create(items, total, page, pageSize);
    }

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IAsyncEnumerable<T> source,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var list = new List<T>();
        await foreach (var item in source.WithCancellation(ct))
            list.Add(item);

        return list.ToPagedResult(page, pageSize);
    }
}
