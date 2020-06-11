using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Utilities
{
	public class ApplicationUserProvider : IApplicationUserProvider
	{
		public ApplicationUser GetApplicationUser()
		{
			return AuthenticationManager.CurrentUser;
		}
	}
}