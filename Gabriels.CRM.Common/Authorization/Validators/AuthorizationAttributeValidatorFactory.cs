using System;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public class AuthorizationAttributeValidatorFactory : IAuthorizationAttributeValidatorFactory
	{
		public IAuthorizationAttributeValidator AuthenticationAttributeValidator { get; set; }
		public IAuthorizationAttributeValidator AuthorizationAttributeValidator { get; set; }

		public AuthorizationAttributeValidatorFactory(Func<AuthenticationAttributeValidator> authenticationAttributeValidatorDelegate, Func<AuthorizationAttributeValidator> authorizationAttributeValidatorDelegate)
		{
			AuthenticationAttributeValidator = authenticationAttributeValidatorDelegate();
			AuthorizationAttributeValidator = authorizationAttributeValidatorDelegate();
		}
	}
}
