using System.Web;
using System.Web.Caching;

namespace Gabriels.CRM.Common.ContextDataProvider.CacheContext
{
	public class CacheContextSetter : BaseCacheContext, IContextSetter
	{
		public bool SetData(string key, object value)
		{
			object locker;
			if (Locks.TryGetValue(key, out var @lock))
			{
				locker = @lock;
			}
			else
			{
				locker = new object();
				Locks.AddOrUpdate(key, locker, (k, v) => value);
			}

			lock (locker)
			{
				if (value != null)
				{
					HttpRuntime.Cache.Add(key, value, 
						null, 
						Cache.NoAbsoluteExpiration, 
						Cache.NoSlidingExpiration, 
						CacheItemPriority.Default, 
						null);
				}
			}

			return true;
		}

		public void RemoveData(string key)
		{
			HttpRuntime.Cache.Remove(key);
		}
	}
}
