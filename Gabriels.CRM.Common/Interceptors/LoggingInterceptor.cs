using System;
using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class LoggingInterceptor : IInterceptor
	{
		IAsyncLoggingInterceptor _asyncInterceptor;

		public LoggingInterceptor(IAsyncLoggingInterceptor asyncInterceptor)
		{
			_asyncInterceptor = asyncInterceptor;
		}

		public void Intercept(IInvocation invocation)
		{
			_asyncInterceptor.ToInterceptor().Intercept(invocation);
		}
	}
}
