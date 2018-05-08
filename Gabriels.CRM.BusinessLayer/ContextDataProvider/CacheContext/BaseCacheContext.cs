using System.Collections.Concurrent;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext
{
	public abstract class BaseCacheContext
	{
		protected static readonly ConcurrentDictionary<string, object> Locks = new ConcurrentDictionary<string, object>();
	}
}
