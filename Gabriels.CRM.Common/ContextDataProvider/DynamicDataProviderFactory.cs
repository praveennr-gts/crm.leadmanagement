using Gabriels.CRM.Common.ContextDataProvider.CacheContext;
using Gabriels.CRM.Common.ContextDataProvider.HttpContext;
using Gabriels.CRM.Common.ContextDataProvider.SessionContext;
using Gabriels.CRM.Common.ContextDataProvider.StaticContext;
using System;
using Gabriels.CRM.Common.ContextDataProvider.CookieContext;

namespace Gabriels.CRM.Common.ContextDataProvider
{
	public class DynamicDataProviderFactory : IDynamicDataProviderFactory
	{
		private object _locker = new object();
		public dynamic CacheDataProvider { get; set; }
		public dynamic CookieDataProvider { get; set; }
		public dynamic HttpDataProvider { get; set; }
		public dynamic SessionDataProvider { get; set; }
		public dynamic StaticDataProvider { get; set; }

		public DynamicDataProviderFactory(Func<CacheContextGetter> cacheContextGetterDelegate, Func<CacheContextSetter> cacheContextSetterDelegate,
											Func<CookieContextGetter> cookieContextGetterDelegate, Func<CookieContextSetter> cookieContextSetterDelegate,
											Func<HttpContextGetter> httpContextGetterDelegate, Func<HttpContextSetter> httpContextSetterDelegate,
											Func<SessionContextGetter> sessionContextGetterDelegate, Func<SessionContextSetter> sessionContextSetterDelegate,
											Func<StaticContextGetter> staticContextGetterDelegate, Func<StaticContextSetter> staticContextSetterDelegate)
		{
			CacheDataProvider = new DynamicDataProvider(cacheContextGetterDelegate(), cacheContextSetterDelegate());
			CookieDataProvider = new DynamicDataProvider(cookieContextGetterDelegate(), cookieContextSetterDelegate());
			HttpDataProvider = new DynamicDataProvider(httpContextGetterDelegate(), httpContextSetterDelegate());
			SessionDataProvider = new DynamicDataProvider(sessionContextGetterDelegate(), sessionContextSetterDelegate());
			StaticDataProvider = new DynamicDataProvider(staticContextGetterDelegate(), staticContextSetterDelegate());
		}

		public T GetOrAdd<T>(dynamic storage, string key, Func<T> valueProvider, object locker = null)
		{
			var value = (T)storage[key];

			if (value != null) return value;

			lock (locker ?? _locker)
			{
				if (value != null) return value;

				value = valueProvider();

				storage[key] = value;
			}

			return value;
		}
	}
}
