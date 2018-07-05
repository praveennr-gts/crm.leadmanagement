using System;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.CacheContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.HttpContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.SessionContext;
using Gabriels.CRM.BusinessLayer.ContextDataProvider.StaticContext;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public class ContextRemoverFactory : IContextRemoverFactory
	{
		public IContextRemover CacheDataRemover { get; set; }
		public IContextRemover HttpDataRemover { get; set; }
		public IContextRemover SessionDataRemover { get; set; }
		public IContextRemover StaticDataRemover { get; set; }

		public ContextRemoverFactory(Func<CacheContextRemover> cacheContextRemoverDelegate, Func<HttpContextRemover> httpContextRemoverDelegate,
			Func<SessionContextRemover> sessionContextRemoverDelegate, Func<StaticContextRemover> staticContextRemoverDelegate)
		{
			CacheDataRemover = cacheContextRemoverDelegate();
			HttpDataRemover = httpContextRemoverDelegate();
			SessionDataRemover = sessionContextRemoverDelegate();
			StaticDataRemover = staticContextRemoverDelegate();
		}
	}
}
