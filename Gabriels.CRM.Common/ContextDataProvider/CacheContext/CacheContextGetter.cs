
using System.Runtime.Caching;

namespace Gabriels.CRM.Common.ContextDataProvider.CacheContext
{
	public class CacheContextGetter : BaseCacheContext, IContextGetter
	{
		public object GetData(string key)
		{
			object locker;
			if (Locks.ContainsKey(key))
				locker = Locks[key];
			else
			{
				locker = new object();
				Locks.AddOrUpdate(key, locker, (k, value) => locker);
			}

			lock (locker)
			{
				return MemoryCache.Default.Get(key);
			}
		}
	}
}
