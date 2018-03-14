using Microsoft.AspNet.SignalR;

namespace LeadManagement.Utilities
{
	public class ApplicationUserIdProvider : IUserIdProvider
	{
		public string GetUserId(IRequest request)
		{
			var currentUser = ApplicationUser.Current;

			return currentUser?.IdAppUser.ToString();
		}
	}
}