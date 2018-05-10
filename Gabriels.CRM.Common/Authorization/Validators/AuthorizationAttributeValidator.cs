using System.Collections.Generic;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public class AuthorizationAttributeValidator : AuthenticationAttributeValidator
	{
		private readonly IAuthorizationManager _authorizationManager;

	    public AuthorizationAttributeValidator(IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider)
			: base(applicationUserProvider)
		{
			_authorizationManager = authorizationManager;
		}

		public override void Validate(IEnumerable<AuthorizeAttribute> attributes)
		{
			base.Validate(attributes);

			if (attributes == null) return;

			foreach (var attribute in attributes)
			{
				if (!_authorizationManager.IsUserAuthorized(attribute.Permissions)) throw new AuthorizationException();
			}
		}
	}
}
