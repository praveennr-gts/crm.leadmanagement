using Castle.DynamicProxy;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.Common.Reflection;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class AsyncCachingInterceptor : IAsyncCachingInterceptor
	{
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		private readonly IReflector _reflector;

		public AsyncCachingInterceptor(IDynamicDataProviderFactory dynamicDataProviderFactory, IReflector reflector)
		{
			_dynamicDataProviderFactory = dynamicDataProviderFactory;

			_reflector = reflector;
		}

		public void InterceptSynchronous(IInvocation invocation)
		{
			var attributes = _reflector.GetAttributes<BypassCacheAttribute>(invocation.MethodInvocationTarget);

			if (attributes == null || !attributes.Any())
			{
				var key = GetCacheKey(invocation);
				var value = _dynamicDataProviderFactory.CacheDataProvider[key];

				if (value == null)
				{
					invocation.Proceed();

					_dynamicDataProviderFactory.CacheDataProvider[key] = invocation.ReturnValue;
				}
				else
				{
					invocation.ReturnValue = value;
				}
			}
			else
			{
				invocation.Proceed();
			}
		}

		public void InterceptAsynchronous(IInvocation invocation)
		{
			throw new NotImplementedException();
		}

		public void InterceptAsynchronous<TResult>(IInvocation invocation)
		{
			invocation.ReturnValue = InternalInterceptAsynchronous<TResult>(invocation);
		}

		private string GetCacheKey(IInvocation invocation)
		{
			var sb = new StringBuilder();

			sb.AppendFormat("_{0}_{1}", invocation.MethodInvocationTarget.DeclaringType.FullName, invocation.MethodInvocationTarget.Name);

			foreach (var argument in invocation.Arguments)
			{
				if (argument != null)
				{
					sb.AppendFormat("_{0}", argument);
				}
			}

			return sb.ToString();
		}

		private async Task<TResult> InternalInterceptAsynchronous<TResult>(IInvocation invocation)
		{
			var attributes = _reflector.GetAttributes<BypassCacheAttribute>(invocation.MethodInvocationTarget);

			if (attributes == null || !attributes.Any())
			{
				var key = GetCacheKey(invocation);
				var value = _dynamicDataProviderFactory.CacheDataProvider[key];

				if (value == null)
				{
					var result = await GetAsyncResult<TResult>(invocation);

					_dynamicDataProviderFactory.CacheDataProvider[key] = result;

					return result;
				}

				return value;
			}

			return await GetAsyncResult<TResult>(invocation);
		}

		private async Task<TResult> GetAsyncResult<TResult>(IInvocation invocation)
		{
			invocation.Proceed();

			var task = (Task<TResult>) invocation.ReturnValue;

			return await task;
		}
	}
}
