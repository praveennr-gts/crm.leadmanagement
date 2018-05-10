using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public class AuthenticationAttributeValidator : IAuthorizationAttributeValidator
	{
		private readonly IApplicationUserProvider _applicationUserProvider;

		public AuthenticationAttributeValidator(IApplicationUserProvider applicationUserProvider)
		{
			_applicationUserProvider = applicationUserProvider;
		}

		public virtual void Validate(IEnumerable<AuthorizeAttribute> attributes)
		{
			if (attributes == null || !attributes.Any()) return;

			if (_applicationUserProvider.GetApplicationUser() == null)
			{
				throw new AuthorizationException();
			}
		}
	}
}
