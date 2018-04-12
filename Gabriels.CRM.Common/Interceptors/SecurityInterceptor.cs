using System;
using System.Linq;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Authorization.Validators;
using Gabriels.CRM.Common.Reflection;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class SecurityInterceptor : IInterceptor
	{
		private IAuthorizationAttributeValidatorFactory authorizationAttributeValidatorFactory { get; set; }

		private readonly IReflector reflector;

		public SecurityInterceptor(IAuthorizationAttributeValidatorFactory authorizationAttributeValidatorFactory, IReflector reflector)
		{
			this.authorizationAttributeValidatorFactory = authorizationAttributeValidatorFactory;
			this.reflector = reflector;
		}

		public void Intercept(IInvocation invocation)
		{
			var attributes = reflector.GetAttributes<AuthorizeAttribute>(invocation.MethodInvocationTarget);

			if (attributes == null || !attributes.Any())
			{
				attributes = reflector.GetAttributes<AuthorizeAttribute>(invocation.TargetType);
			}

			authorizationAttributeValidatorFactory.AuthorizationAttributeValidator.Validate(attributes);

			invocation.Proceed();
		}
	}
}
