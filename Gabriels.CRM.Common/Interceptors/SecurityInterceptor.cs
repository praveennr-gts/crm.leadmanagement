using System;
using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class SecurityInterceptor : IInterceptor
	{
		IAsyncSecurityInterceptor _asyncInterceptor;

		public SecurityInterceptor(IAsyncSecurityInterceptor asyncInterceptor)
		{
			_asyncInterceptor = asyncInterceptor;
		}

		public void Intercept(IInvocation invocation)
		{
			_asyncInterceptor.ToInterceptor().Intercept(invocation);
		}
	}
}
