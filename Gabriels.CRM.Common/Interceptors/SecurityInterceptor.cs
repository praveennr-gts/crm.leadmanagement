using System;
using System.Linq;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Reflection;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class SecurityInterceptor : IInterceptor
	{
		private readonly IAuthorizationAttributeValidator authorizationAttributeValidator;

		private readonly IReflector reflector;

		public SecurityInterceptor(IAuthorizationAttributeValidator authorizationAttributeValidator, IReflector reflector)
		{
			this.authorizationAttributeValidator = authorizationAttributeValidator;
			this.reflector = reflector;
		}

		public void Intercept(IInvocation invocation)
		{
			var attributes = reflector.GetAttributes<AuthorizeAttribute>(invocation.MethodInvocationTarget);
			
			if (attributes == null || !attributes.Any())
			{
				attributes = reflector.GetAttributes<AuthorizeAttribute>(invocation.TargetType);
			}

			authorizationAttributeValidator.Validate(attributes);

			invocation.Proceed();
		}
	}
}
