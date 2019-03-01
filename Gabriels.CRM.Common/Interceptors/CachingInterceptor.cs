using Castle.DynamicProxy;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.Common.Reflection;
using System;
using System.Linq;
using System.Text;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class CachingInterceptor : IInterceptor
	{
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		private readonly IReflector _reflector;

		public CachingInterceptor(IDynamicDataProviderFactory dynamicDataProviderFactory, IReflector reflector)
		{
			_dynamicDataProviderFactory = dynamicDataProviderFactory;

			_reflector = reflector;
		}

		public void Intercept(IInvocation invocation)
		{
			var attributes = _reflector.GetAttributes<BypassCacheAttribute>(invocation.MethodInvocationTarget);

			if (attributes != null && attributes.Any())
			{
				invocation.Proceed();
				return;
			}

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
