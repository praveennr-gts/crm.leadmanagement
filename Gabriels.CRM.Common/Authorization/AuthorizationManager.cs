using Gabriels.CRM.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.Common.Authorization
{
	public class AuthorizationManager : IAuthorizationManager
	{
		private readonly IApplicationUserProvider _applicationUserProvider;

		public AuthorizationManager(IApplicationUserProvider applicationUserProvider)
		{
			_applicationUserProvider = applicationUserProvider;
		}

		public bool IsUserAuthorized(string permission, int? idAppUserContext = null)
		{
			return IsUserAuthorized(new[] { permission }, idAppUserContext);
		}

		public bool IsUserAuthorized(IEnumerable<string> permissions, int? idAppUserContext = null)
		{
			var applicationUser = _applicationUserProvider.GetApplicationUser();

			if (applicationUser == null) return false;

			var contextIdentifier = idAppUserContext.HasValue ? idAppUserContext : applicationUser.CurrentContext.IdAppUserContext;

			if (applicationUser.Contexts == null || !applicationUser.Contexts.Any()) return false;

			var context = applicationUser.Contexts.FirstOrDefault(item => item.IdAppUserContext == contextIdentifier);

			var isUserAuthorized = context != null && permissions.All(permission =>
			{
				var hasPermission = context.Permissions.Contains(permission);

				if (!hasPermission)
				{
					ExceptionLogger.LogInfo(new AuthorizationException(applicationUser.IdAppUser, permission));
				}

				return hasPermission;
			});

			return isUserAuthorized;
		}

		public bool UserHasPermissions(IEnumerable<string> permissions)
		{
			if (permissions == null || !permissions.Any()) return false;

			var applicationUser = _applicationUserProvider.GetApplicationUser();

			if (applicationUser == null) return false;

			return permissions.All(permission =>
			{
				var hasPermission = applicationUser.Permissions.Contains(permission);

				if (!hasPermission)
				{
					ExceptionLogger.LogInfo(new AuthorizationException(applicationUser.IdAppUser, permission));
				}

				return hasPermission;
			});
		}

		public bool UserHasConsultantBehaviour
		{
			get
			{
				return IsUserAuthorized(PermissionKey.HasConsultantBehavior) || IsUserAuthorized(PermissionKey.HasCityRealtyConsultantBehavior) || IsUserAuthorized(PermissionKey.HasClearingCenterConsultantBehavior);
			}
		}

		public bool UserHasCityRealtyManagerBehaviour
		{
			get
			{
				return IsUserAuthorized(PermissionKey.HasCityRealtyManagerBehavior);
			}
		}

		public bool UserHasClearingCenterManagerBehaviour
		{
			get
			{
				return IsUserAuthorized(PermissionKey.HasClearingCenterManagerBehavior);
			}
		}

		public bool UserHasCityRealtyConsultantBehaviour
		{
			get
			{
				return IsUserAuthorized(PermissionKey.HasCityRealtyConsultantBehavior);
			}
		}

		public bool UserHasClearingCenterConsultantBehaviour
		{
			get
			{
				return IsUserAuthorized(PermissionKey.HasClearingCenterConsultantBehavior);
			}
		}
		
	}
}