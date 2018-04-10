using System.Collections.Generic;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public class AuthorizationAttributeValidator : AuthenticationAttributeValidator
	{
		private readonly IAuthorizationManager authorizationManager;

		private readonly IApplicationUserProvider applicationUserProvider;

		public AuthorizationAttributeValidator(IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider)
			: base(applicationUserProvider)
		{
			this.authorizationManager = authorizationManager;
		}

		public void Validate(IEnumerable<AuthorizeAttribute> attributes)
		{
			base.Validate(attributes);

			if (attributes == null) return;

			foreach (var attribute in attributes)
			{
				if (!authorizationManager.IsUserAuthorized(attribute.Permissions)) throw new AuthorizationException();
			}
		}
	}
}
