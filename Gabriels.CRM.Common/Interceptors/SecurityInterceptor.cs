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
		private IAuthorizationAttributeValidatorFactory _authorizationAttributeValidatorFactory { get; set; }

		private readonly IReflector _reflector;

		public SecurityInterceptor(IAuthorizationAttributeValidatorFactory authorizationAttributeValidatorFactory, IReflector reflector)
		{
			_authorizationAttributeValidatorFactory = authorizationAttributeValidatorFactory;
			_reflector = reflector;
		}

		public void Intercept(IInvocation invocation)
		{
			var attributes = _reflector.GetAttributes<AuthorizeAttribute>(invocation.MethodInvocationTarget);

			if (attributes == null || !attributes.Any())
			{
				attributes = _reflector.GetAttributes<AuthorizeAttribute>(invocation.TargetType);
			}

			_authorizationAttributeValidatorFactory.AuthorizationAttributeValidator.Validate(attributes);

			invocation.Proceed();
		}
	}
}
