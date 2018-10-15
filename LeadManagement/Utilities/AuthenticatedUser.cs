using System;
using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace LeadManagement.Utilities
{
	internal class AuthenticatedUser
	{
		private readonly string _sessionId;

		public ApplicationUser ApplicationUser { get; private set; }

		public DateTime AuthenticationDateTime { get; private set; }

		public AuthenticatedUser(ApplicationUser applicationUser, string sessionId)
		{
			ApplicationUser = applicationUser;
			_sessionId = sessionId;
			AuthenticationDateTime = DateTime.Now;
		}

		public bool IsValidForSession(string sessionIdToCheck)
		{
			return 
				// if the session id to check against is null, then the thread cannot claim more recent data
				sessionIdToCheck == null 
				// else if check that sessions match
				|| (_sessionId != null && _sessionId.Equals(sessionIdToCheck));
		}
	}
}