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

			var isUserAuthorized = context != null && permissions.All(permission =>
			{
				var hasPermission = context.Permissions.Contains(permission);
				
				if (!hasPermission)
				{
					ExceptionLogger.LogInfo(string.Format("Missing permission! IdAppUser: {0} Required permission: {1}", applicationUser.IdAppUser, permission));
				}

				return hasPermission;
			});

			return isUserAuthorized;
		}

		public bool UserHasPermissions(IEnumerable<string> permissions)
		{
			if (permissions == null || !permissions.Any()) return false;

			var applicationUser = applicationUserProvider.GetApplicationUser();

			if (applicationUser == null) return false;

			return permissions.All(permission =>
			{
				var hasPermission = applicationUser.Permissions.Contains(permission);

				if (!hasPermission)
				{
					ExceptionLogger.LogInfo(string.Format("Missing permission! IdAppUser: {0} Required permission: {1}", applicationUser.IdAppUser, permission));
				}

				return hasPermission;
			});

		}
	}
}