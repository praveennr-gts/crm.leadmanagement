using Castle.DynamicProxy;
using Gabriels.CRM.Common.ContextDataProvider;
using System;
using System.Text;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class CachingInterceptor : IInterceptor
	{
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		public CachingInterceptor(IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		public void Intercept(IInvocation invocation)
		{
			var key = GetCacheKey(invocation);
			var value = _dynamicDataProviderFactory.CacheDataProvider[key];

			if (value != null)
			{
				invocation.ReturnValue = value;
				return;
			}
			
			invocation.Proceed();

			_dynamicDataProviderFactory.CacheDataProvider[key] = invocation.ReturnValue;
		}

		private string GetCacheKey(IInvocation invocation)
		{
			var sb = new StringBuilder();

			sb.AppendFormat("_{0}_{1}", invocation.MethodInvocationTarget.DeclaringType.FullName, invocation.MethodInvocationTarget.Name);

			foreach (var argument in invocation.Arguments)
			{
				if (argument != null)
				{
					sb.AppendFormat("_{0}", argument.ToString());
				}
			}

			return sb.ToString();
		}
	}
}
