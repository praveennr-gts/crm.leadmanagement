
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
	}
}
