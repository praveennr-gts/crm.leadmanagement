using System.Collections.Concurrent;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext
{
	public abstract class BaseStaticContext
	{
		protected static readonly ConcurrentDictionary<string, object> Store = new ConcurrentDictionary<string, object>();
	}
}
