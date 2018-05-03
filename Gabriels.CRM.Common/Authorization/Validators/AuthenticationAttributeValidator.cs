using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public class AuthenticationAttributeValidator : IAuthorizationAttributeValidator
	{
		private readonly IApplicationUserProvider applicationUserProvider;

		public AuthenticationAttributeValidator(IApplicationUserProvider applicationUserProvider)
		{
			this.applicationUserProvider = applicationUserProvider;
		}

		public void Validate(IEnumerable<AuthorizeAttribute> attributes)
		{
			if (attributes == null || !attributes.Any()) return;

			if (applicationUserProvider.GetApplicationUser() == null)
			{
				throw new AuthorizationException();
			}
		}
	}
}
