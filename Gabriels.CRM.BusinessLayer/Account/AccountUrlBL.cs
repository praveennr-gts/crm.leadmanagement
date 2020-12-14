using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AccountUrlBL : BaseBL, IAccountUrlBL
	{
		private readonly IApplicationUserProvider _applicationUserProvider;

		public AccountUrlBL(IApplicationUserProvider applicationUserProvider)
		{
			_applicationUserProvider = applicationUserProvider;
		}
		public string GetLoginPingUrl()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return $"https://{user.Website.VelocityWebsiteUrl}/session_ping";
		}

		public string GetLoginAuthenticateUrl()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return $"https://{user.Website.VelocityWebsiteUrl}/session_authenticate_with_token/{user.Token}";
		}

		public string GetLogoutUrl()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return $"https://{user.Website.VelocityWebsiteUrl}/session_logout";
		}
	}
}
