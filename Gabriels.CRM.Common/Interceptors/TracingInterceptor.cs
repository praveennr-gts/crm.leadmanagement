using System;
using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class TracingInterceptor : IInterceptor
	{
		IAsyncTracingInterceptor _asyncInterceptor;

		public TracingInterceptor(IAsyncTracingInterceptor asyncInterceptor)
		{
			_asyncInterceptor = asyncInterceptor;
		}

		public void Intercept(IInvocation invocation)
		{
			_asyncInterceptor.ToInterceptor().Intercept(invocation);
		}
	}
}
