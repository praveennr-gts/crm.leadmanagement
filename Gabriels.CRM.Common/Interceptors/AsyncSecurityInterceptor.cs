using System;
using System.Linq;
using System.Threading.Tasks;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Reflection;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class AsyncSecurityInterceptor : IAsyncSecurityInterceptor
	{
		//private IAuthorizationAttributeValidatorFactory _authorizationAttributeValidatorFactory { get; set; }

		private readonly IReflector _reflector;

		public AsyncSecurityInterceptor(IReflector reflector)//, IAuthorizationAttributeValidatorFactory authorizationAttributeValidatorFactory)
		{
			//_authorizationAttributeValidatorFactory = authorizationAttributeValidatorFactory;
			_reflector = reflector;
		}

		public void InterceptSynchronous(IInvocation invocation)
		{
			ExecutePreInvocationStep(invocation);

			invocation.Proceed();
		}

		public void InterceptAsynchronous(IInvocation invocation)
		{
			invocation.ReturnValue = InternalInterceptAsynchronous(invocation);
		}

		public void InterceptAsynchronous<TResult>(IInvocation invocation)
		{
			invocation.ReturnValue = InternalInterceptAsynchronous<TResult>(invocation);
		}

		private void ExecutePreInvocationStep(IInvocation invocation)
		{
			var attributes = _reflector.GetAttributes<AuthorizeAttribute>(invocation.MethodInvocationTarget);

			if (attributes == null || !attributes.Any())
			{
				attributes = _reflector.GetAttributes<AuthorizeAttribute>(invocation.TargetType);
			}

			//_authorizationAttributeValidatorFactory.AuthorizationAttributeValidator.Validate(attributes);
		}
		
		private async Task InternalInterceptAsynchronous(IInvocation invocation)
		{
			ExecutePreInvocationStep(invocation);

			invocation.Proceed();

			var task = (Task)invocation.ReturnValue;

			await task;
		}
		
		private async Task<TResult> InternalInterceptAsynchronous<TResult>(IInvocation invocation)
		{
			ExecutePreInvocationStep(invocation);

			invocation.Proceed();

			var task = (Task<TResult>)invocation.ReturnValue;

			var result = await task;

			return result;
		}
	}
}
