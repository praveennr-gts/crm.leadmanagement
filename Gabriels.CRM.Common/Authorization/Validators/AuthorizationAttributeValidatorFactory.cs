using System;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public class AuthorizationAttributeValidatorFactory : IAuthorizationAttributeValidatorFactory
	{
		public IAuthorizationAttributeValidator AuthenticationAttributeValidator { get; set; }
		public IAuthorizationAttributeValidator AuthorizationAttributeValidator { get; set; }

		public AuthorizationAttributeValidatorFactory(Func<AuthenticationAttributeValidator> AuthenticationAttributeValidatorDelegate, Func<AuthorizationAttributeValidator> AuthorizationAttributeValidatorDelegate)
		{
			AuthenticationAttributeValidator = AuthenticationAttributeValidatorDelegate();
			AuthorizationAttributeValidator = AuthorizationAttributeValidatorDelegate();
		}
	}
}
