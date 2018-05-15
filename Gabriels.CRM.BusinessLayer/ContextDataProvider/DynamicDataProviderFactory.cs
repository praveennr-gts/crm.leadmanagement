using System;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public class DynamicDataProviderFactory : IDynamicDataProviderFactory
	{
		public dynamic CacheDataProvider { get; set; }
		public dynamic HttpDataProvider { get; set; }
		public dynamic SessionDataProvider { get; set; }
		public dynamic StaticDataProvider { get; set; }

		public DynamicDataProviderFactory(Func<CacheContextGetter> cacheContextGetterDelegate, Func<CacheContextSetter> cacheContextSetterDelegate,
										  Func<HttpContextGetter> httpContextGetterDelegate, Func<HttpContextSetter> httpContextSetterDelegate,
										  Func<SessionContextGetter> sessionContextGetterDelegate, Func<SessionContextSetter> sessionContextSetterDelegate,
										  Func<StaticContextGetter> staticContextGetterDelegate, Func<StaticContextSetter> staticContextSetterDelegate)
		{
			CacheDataProvider = new DynamicDataProvider(cacheContextGetterDelegate(), cacheContextSetterDelegate());
			HttpDataProvider = new DynamicDataProvider(httpContextGetterDelegate(), httpContextSetterDelegate());
			SessionDataProvider = new DynamicDataProvider(sessionContextGetterDelegate(), sessionContextSetterDelegate());
			StaticDataProvider = new DynamicDataProvider(staticContextGetterDelegate(), staticContextSetterDelegate());
		}

	}
}
