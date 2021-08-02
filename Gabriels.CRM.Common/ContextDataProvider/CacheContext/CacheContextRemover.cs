using System.Collections.Generic;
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

		public IEnumerable<string> GetAllKeys()
		{
			var keys = new List<string>();

			var enumerator = HttpRuntime.Cache.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Key != null) keys.Add(enumerator.Key.ToString());
			}

			return keys;
		}
	}
}
