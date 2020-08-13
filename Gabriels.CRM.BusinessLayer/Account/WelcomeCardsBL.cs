using System;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Web;
using Gabriels.CRM.DataAccessLayer.Account;
using System.Threading.Tasks;
using System.Web;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class WelcomeCardsBL : BaseBL, IWelcomeCardsBL
	{
		private readonly IAdminToolSSODAL _adminToolSSODAL;

		private readonly IWebRequestor _webRequestor;

		private readonly IApplicationUserProvider _applicationUserProvider;

		private const string VelocityUserAgent = "Velocity";

		public WelcomeCardsBL(IAdminToolSSODAL adminToolSSODAL, IApplicationUserProvider applicationUserProvider, IWebRequestor webRequestor)
		{
			_adminToolSSODAL = adminToolSSODAL;
			_applicationUserProvider = applicationUserProvider;
			_webRequestor = webRequestor;
		}

		public async Task SendWelcomeCardAsync(string adminV4SSOUrl, string imageUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = $"provider=velocity&" +
			                  $"action=getToken&" +
			                  $"section=paw.templates&" +
			                  $"username={user.Email}&" +
			                  $"email={user.Email}&" +
			                  $"idAgent={user.CurrentContext?.IdAgent ?? string.Empty}&" +
			                  $"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"{adminV4SSOUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSSODAL.GetTokenInfo(url);

			await _webRequestor.GetWithNoResultAsync($"{new Uri(url).Scheme}:{tokenInfo.BaseUrl}/imageuploader.ashx?" +
																			$"SSOToken={tokenInfo.Token}&" +
																			$"imageUrl={HttpUtility.UrlEncode(imageUrl)}&" +
																			$"path=gold site cards", VelocityUserAgent);
		}
	}
}
