using Gabriels.CRM.LeadManagement;
using Microsoft.AspNet.SignalR;

namespace LeadManagement.Utilities
{
	public class ApplicationUserIdProvider : IUserIdProvider
	{
		public string GetUserId(IRequest request)
		{
			var currentUser = ApplicationUser.Current;

			return currentUser == null ? null : currentUser.IdAppUser.ToString();
		}
	}
}