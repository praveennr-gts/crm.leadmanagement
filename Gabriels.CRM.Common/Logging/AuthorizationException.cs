using System.Collections.Generic;

namespace Gabriels.CRM.Common.Logging
{
	public class AuthorizationException : CRMException
	{
		public AuthorizationException() : base("Not authorized!")
		{
			
		}

		public AuthorizationException(int idAppUser, string permission)
			: base(string.Format("Not authorized! IdAppUser: {0} Required permission: {1}", idAppUser, permission))
		{

		}

		public AuthorizationException(int idAppUser, IEnumerable<string> permissions)
			: base(string.Format("Not authorized! IdAppUser: {0} Required permissions: {1}", idAppUser, string.Join(",", permissions)))
		{

		}

		public AuthorizationException(string view)
			: base(string.Format("Not authorized! View: {0}", view))
		{

		}
	}
}
