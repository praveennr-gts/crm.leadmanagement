using System;
using System.Text;
using System.Threading.Tasks;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class AsyncLoggingInterceptor : IAsyncLoggingInterceptor
	{
		public void InterceptSynchronous(IInvocation invocation)
		{
			try
			{
				invocation.Proceed();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(GetInvocationDetails(invocation), ex));
				throw;
			}
		}

		public void InterceptAsynchronous(IInvocation invocation)
		{
			invocation.ReturnValue = InternalInterceptAsynchronous(invocation);
		}

		public void InterceptAsynchronous<TResult>(IInvocation invocation)
		{
			invocation.ReturnValue = InternalInterceptAsynchronous<TResult>(invocation);
		}

		private async Task InternalInterceptAsynchronous(IInvocation invocation)
		{
			ExceptionLogger.LogInfo(() => GetInvocationDetails(invocation));

			try
			{
				invocation.Proceed();

				var task = (Task)invocation.ReturnValue;

				await task;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(GetInvocationDetails(invocation), ex));
				throw;
			}
		}

		private async Task<TResult> InternalInterceptAsynchronous<TResult>(IInvocation invocation)
		{
			ExceptionLogger.LogInfo(() => GetInvocationDetails(invocation));

			try
			{
				invocation.Proceed();

				var task = (Task<TResult>)invocation.ReturnValue;

				var result = await task;

				return result;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(GetInvocationDetails(invocation), ex));
				throw;
			}
		}

		private string GetInvocationDetails(IInvocation invocation)
		{
			StringBuilder result = new StringBuilder();

			result.AppendFormat(Environment.NewLine + 
								"Class: {0}" + Environment.NewLine +
								"Method: {1}" + Environment.NewLine +
								"Params: " + Environment.NewLine, invocation.MethodInvocationTarget.DeclaringType.FullName, invocation.MethodInvocationTarget.Name);
			var parameters = invocation.Method.GetParameters();
			for (var i = 0; i < parameters.Length; i++)
			{
				result.AppendFormat("\t{0}: {1}", parameters[i].Name, invocation.Arguments[i]);
			}

			result.AppendLine();

			return result.ToString();
		}
	}
}
