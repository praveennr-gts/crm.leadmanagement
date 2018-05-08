using System;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public class DynamicDataProviderFactory : IDynamicDataProviderFactory
	{
		public dynamic DynamicCacheDataProvider { get; set; }
		public dynamic DynamicHttpDataProvider { get; set; }
		public dynamic DynamicSessionDataProvider { get; set; }
		public dynamic DynamicStaticDataProvider { get; set; }

		public DynamicDataProviderFactory(Func<CacheContextGetter> cacheContextGetterDelegate, Func<CacheContextSetter> cacheContextSetterDelegate,
										  Func<HttpContextGetter> httpContextGetterDelegate, Func<HttpContextSetter> httpContextSetterDelegate,
										  Func<SessionContextGetter> sessionContextGetterDelegate, Func<SessionContextSetter> sessionContextSetterDelegate,
										  Func<StaticContextGetter> staticContextGetterDelegate, Func<StaticContextSetter> staticContextSetterDelegate)
		{
			DynamicCacheDataProvider = new DynamicDataProvider(cacheContextGetterDelegate(), cacheContextSetterDelegate());
			DynamicHttpDataProvider = new DynamicDataProvider(httpContextGetterDelegate(), httpContextSetterDelegate());
			DynamicSessionDataProvider = new DynamicDataProvider(sessionContextGetterDelegate(), sessionContextSetterDelegate());
			DynamicStaticDataProvider = new DynamicDataProvider(staticContextGetterDelegate(), staticContextSetterDelegate());
		}

	}
}
