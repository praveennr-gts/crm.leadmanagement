using System.Collections.Generic;

namespace Gabriels.CRM.Common.Authorization
{
	public interface IAuthorizationManager
	{
		bool IsUserAuthorized(string permission, int? idAppUserContext = null);

		bool IsUserAuthorized(IEnumerable<string> permissions, int? idAppUserContext = null);

		bool UserHasPermissions(IEnumerable<string> permissions);

		bool UserHasConsultantBehaviour { get; }

		bool UserHasManagerBehaviour { get; }

		bool IsConfigurationFeatureEnabled(string key);
	}
}