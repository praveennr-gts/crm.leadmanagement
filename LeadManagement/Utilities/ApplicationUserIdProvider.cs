using Gabriels.CRM.LeadManagement;
using Microsoft.AspNet.SignalR;

namespace LeadManagement.Utilities
{
	public class ApplicationUserIdProvider : IUserIdProvider
	{
		public string GetUserId(IRequest request)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			return currentUser?.IdAppUser.ToString();
		}
	}
}