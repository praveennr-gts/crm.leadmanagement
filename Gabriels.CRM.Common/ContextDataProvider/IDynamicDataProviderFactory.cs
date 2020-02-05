using System;

namespace Gabriels.CRM.Common.ContextDataProvider
{
	public interface IDynamicDataProviderFactory
	{
		dynamic CacheDataProvider { get; set; }
		dynamic CookieDataProvider { get; set; }
		dynamic HttpDataProvider { get; set; }
		dynamic SessionDataProvider { get; set; }
		dynamic StaticDataProvider { get; set; }

		T GetOrAdd<T>(dynamic storage, string key, Func<T> valueProviderr, object locker = null);
	}
}