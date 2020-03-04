using Castle.DynamicProxy;
using System;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class CachingInterceptor : IInterceptor
	{
		IAsyncCachingInterceptor _asyncInterceptor;

		public CachingInterceptor(IAsyncCachingInterceptor asyncInterceptor)
		{
			_asyncInterceptor = asyncInterceptor;
		}

		public void Intercept(IInvocation invocation)
		{
			_asyncInterceptor.ToInterceptor().Intercept(invocation);
		}
    }
}
