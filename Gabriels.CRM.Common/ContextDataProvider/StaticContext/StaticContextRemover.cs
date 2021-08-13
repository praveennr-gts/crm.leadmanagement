using System.Collections.Generic;

namespace Gabriels.CRM.Common.ContextDataProvider.StaticContext
{
	public class StaticContextRemover : BaseStaticContext, IContextRemover
	{
		public bool RemoveData(string key)
		{
			object value;
			return Store.TryRemove(key, out value);
		}

		public IEnumerable<string> GetAllKeys()
		{
			return Store.Keys;
		}
	}
}
