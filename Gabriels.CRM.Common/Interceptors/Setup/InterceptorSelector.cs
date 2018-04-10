using System;
using System.Reflection;
using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors.Setup
{
	public class InterceptorSelector : IInterceptorSelector
	{
		public IInterceptor[] SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors)
		{
			return interceptors;
		}
	}
}
