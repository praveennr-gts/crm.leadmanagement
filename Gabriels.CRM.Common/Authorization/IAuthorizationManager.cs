using System.Collections.Generic;

namespace Gabriels.CRM.Common.Authorization
{
	public interface IAuthorizationManager
	{
		void AuthorizeUser(string permission);
		
		void AuthorizeUser(IEnumerable<string> permissions);

		void AuthorizeUser(int idAppUserContext, string permission);

		void AuthorizeUser(int idAppUserContext, IEnumerable<string> permissions);

		bool IsUserAuthorized(string permission);
		
		bool IsUserAuthorized(IEnumerable<string> permissions);

		bool IsUserAuthorized(int idAppUserContext, string permission);

		bool IsUserAuthorized(int idAppUserContext, IEnumerable<string> permissions);
	}
}