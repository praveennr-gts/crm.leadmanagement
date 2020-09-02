using System.Collections.Generic;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.Monitor.Fakes
{
	public class AuthorizationManager : IAuthorizationManager
	{
		public bool IsUserAuthorized(string permission, int? idAppUserContext = null)
		{
			return false;
		}

		public bool IsUserAuthorized(IEnumerable<string> permissions, int? idAppUserContext = null)
		{
			return false;
		}

		public bool UserHasPermissions(IEnumerable<string> permissions)
		{
			return false;
		}

		public bool UserHasConsultantBehaviour { get; }
		public bool UserHasCityRealtyManagerBehaviour { get; }
		public bool UserHasClearingCenterManagerBehaviour { get; }
		public bool UserHasCityRealtyConsultantBehaviour { get; }
		public bool UserHasClearingCenterConsultantBehaviour { get; }
	}
}