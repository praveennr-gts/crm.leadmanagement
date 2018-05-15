using System.Web;
using System.Web.Caching;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext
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
				HttpRuntime.Cache.Add(key, value, null, Cache.NoAbsoluteExpiration, Cache.NoSlidingExpiration,
					CacheItemPriority.Default, null);
			}
			return true;
		}
	}
}
