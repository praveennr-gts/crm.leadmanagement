using System;
using Gabriels.CRM.Common.ContextDataProvider.CacheContext;
using Gabriels.CRM.Common.ContextDataProvider.CookieContext;
using Gabriels.CRM.Common.ContextDataProvider.HttpContext;
using Gabriels.CRM.Common.ContextDataProvider.SessionContext;
using Gabriels.CRM.Common.ContextDataProvider.StaticContext;

namespace Gabriels.CRM.Common.ContextDataProvider
{
	public class ContextRemoverFactory : IContextRemoverFactory
	{
		public IContextRemover CacheDataRemover { get; set; }
		public IContextRemover CookieDataRemover { get; set; }
		public IContextRemover HttpDataRemover { get; set; }
		public IContextRemover SessionDataRemover { get; set; }
		public IContextRemover StaticDataRemover { get; set; }

		public ContextRemoverFactory(Func<CacheContextRemover> cacheContextRemoverDelegate, Func<CookieContextRemover> cookieContextRemoverDelegate,
			Func<HttpContextRemover> httpContextRemoverDelegate,
			Func<SessionContextRemover> sessionContextRemoverDelegate, Func<StaticContextRemover> staticContextRemoverDelegate)
		{
			CacheDataRemover = cacheContextRemoverDelegate();
			CookieDataRemover = cookieContextRemoverDelegate();
			HttpDataRemover = httpContextRemoverDelegate();
			SessionDataRemover = sessionContextRemoverDelegate();
			StaticDataRemover = staticContextRemoverDelegate();
		}
	}
}
