using System;
using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class CachingInterceptor : IInterceptor
	{
		public void Intercept(IInvocation invocation)
		{
			invocation.Proceed();
		}
	}
}
