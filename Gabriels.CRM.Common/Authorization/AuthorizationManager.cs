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

		public void AuthorizeUser(string permission)
		{
			var applicationUser = applicationUserProvider.GetApplicationUser();

			AuthorizeUser(applicationUser.CurrentContext, new[] { permission });
		}

		public void AuthorizeUser(IEnumerable<string> permissions)
		{
			var applicationUser = applicationUserProvider.GetApplicationUser();

			AuthorizeUser(applicationUser.CurrentContext, permissions);
		}

		public void AuthorizeUser(int idAppUserContext, string permission)
		{
			AuthorizeUser(idAppUserContext, new[] { permission });
		}

		public void AuthorizeUser(int idAppUserContext, IEnumerable<string> permissions)
		{
			var authorized = IsUserAuthorized(idAppUserContext, permissions);

			if (!authorized) throw new AuthorizationException();
		}

		public bool IsUserAuthorized(string permission)
		{
			var applicationUser = applicationUserProvider.GetApplicationUser();

			bool isUserAuthorized = IsUserAuthorized(applicationUser.CurrentContext, new[] { permission });

			if (!isUserAuthorized) 
				ExceptionLogger.LogException(new AuthorizationException(applicationUser.IdAppUser, permission));

			return isUserAuthorized;
		}

		public bool IsUserAuthorized(IEnumerable<string> permissions)
		{
			var applicationUser = applicationUserProvider.GetApplicationUser();

			bool isUserAuthorized = IsUserAuthorized(applicationUser.CurrentContext, permissions);

			if (!isUserAuthorized)
				ExceptionLogger.LogException(new AuthorizationException(applicationUser.IdAppUser, permissions));

			return isUserAuthorized;
		}

		public bool IsUserAuthorized(int idAppUserContext, string permission)
		{
			return IsUserAuthorized(idAppUserContext, new[] { permission });
		}

		public bool IsUserAuthorized(int idAppUserContext, IEnumerable<string> permissions)
		{
			var applicationUser = applicationUserProvider.GetApplicationUser();

			var context = applicationUser.Contexts.FirstOrDefault(item => item.IdAppUserContext == idAppUserContext);

			return context != null && permissions.All(permission => context.Permissions.Contains(permission));
		}
	}
}