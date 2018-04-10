using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Authorization
{
	public class AuthorizationAttributeValidator : IAuthorizationAttributeValidator
	{
		private readonly IAuthorizationManager authorizationManager;

		private readonly IApplicationUserProvider applicationUserProvider;

		public AuthorizationAttributeValidator(IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider)
		{
			this.authorizationManager = authorizationManager;

			this.applicationUserProvider = applicationUserProvider;
		}

		public void Validate(IEnumerable<AuthorizeAttribute> attributes)
		{
			if (attributes == null || !attributes.Any()) return;

			if (applicationUserProvider.GetApplicationUser() == null)
			{
				throw new AuthorizationException();
			}

			foreach (var attribute in attributes)
			{
				if(!authorizationManager.IsUserAuthorized(attribute.Permissions)) throw new AuthorizationException();
			}
		}
	}
}
