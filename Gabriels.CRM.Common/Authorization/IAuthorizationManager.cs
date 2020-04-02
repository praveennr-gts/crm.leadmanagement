using System.Collections.Generic;

namespace Gabriels.CRM.Common.Authorization
{
	public interface IAuthorizationManager
	{
		bool IsUserAuthorized(string permission, int? idAppUserContext = null);

		bool IsUserAuthorized(IEnumerable<string> permissions, int? idAppUserContext = null);

		bool UserHasPermissions(IEnumerable<string> permissions);

		bool UserHasConsultantBehaviour { get; }

		bool UserHasCityRealtyConsultantBehavior { get; }

		bool UserHasClearingCenterConsultantBehavior { get; }

		bool UserHasCityRealtyManagerBehaviour { get; }

		bool UserHasClearingCenterManagerBehaviour { get; }
	}
}