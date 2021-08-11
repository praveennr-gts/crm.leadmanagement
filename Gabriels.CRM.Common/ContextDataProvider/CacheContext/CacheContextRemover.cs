using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;

namespace Gabriels.CRM.Common.ContextDataProvider.CacheContext
{
	public class CacheContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			MemoryCache.Default.Remove(key);

			return true;
		}

		public IEnumerable<string> GetAllKeys()
		{
			return MemoryCache.Default.ToDictionary(item => item.Key, item => item.Value).Keys;
		}
	}
}
