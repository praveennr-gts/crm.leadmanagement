using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Authorization
{
	public class AuthorizationManager : IAuthorizationManager
	{
		private readonly IApplicationUserProvider applicationUserProvider;

		public AuthorizationManager(IApplicationUserProvider applicationUserProvider)
		{
			this.applicationUserProvider = applicationUserProvider;
		}

		public bool IsUserAuthorized(string permission, int? idAppUserContext = null)
		{
			return IsUserAuthorized(new[] { permission }, idAppUserContext);
		}

		public bool IsUserAuthorized(IEnumerable<string> permissions, int? idAppUserContext = null)
		{
			var applicationUser = applicationUserProvider.GetApplicationUser();

			if (applicationUser == null) return false;

			var contextIdentifier = idAppUserContext.HasValue ? idAppUserContext : applicationUser.CurrentContext;

			if (applicationUser.Contexts == null || !applicationUser.Contexts.Any()) return false;

			var context = applicationUser.Contexts.FirstOrDefault(item => item.IdAppUserContext == contextIdentifier);

			return context != null && permissions.All(permission => context.Permissions.Contains(permission));
		}
	}
}