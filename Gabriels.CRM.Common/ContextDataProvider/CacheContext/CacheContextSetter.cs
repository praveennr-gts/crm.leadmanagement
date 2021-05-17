
using System.Runtime.Caching;

namespace Gabriels.CRM.Common.ContextDataProvider.CacheContext
{
	public class CacheContextSetter : BaseCacheContext, IContextSetter
	{
		public bool SetData(string key, object value)
		{
			object locker;
			if (Locks.ContainsKey(key))
				locker = Locks[key];
			else
			{
				locker = new object();
				Locks.AddOrUpdate(key, locker, (k, v) => value);
			}

			lock (locker)
			{
				MemoryCache.Default.Add(key, value, new CacheItemPolicy());
			}
			return true;
		}
	}
}
