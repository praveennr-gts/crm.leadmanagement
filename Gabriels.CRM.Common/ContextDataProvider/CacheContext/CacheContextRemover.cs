using System.Web;

namespace Gabriels.CRM.Common.ContextDataProvider.CacheContext
{
	public class CacheContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			HttpRuntime.Cache.Remove(key);

			return true;
		}
	}
}
