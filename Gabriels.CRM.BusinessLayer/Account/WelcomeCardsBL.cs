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

		public const string VelocitySectionWelcomeCards = "welcome-cards";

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
							$"section={VelocitySectionWelcomeCards}&" +
							$"username={user.Email}&" +
							$"email={user.Email}&" +
							$"idAgent={user.IdUser}&" +
							$"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"http://{adminV4SSOUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSSODAL.GetTokenInfo(url);

			await _webRequestor.GetWithNoResultAsync($"{tokenInfo.BaseUrl}/imageuploader.ashx?" +
																			$"SSOToken={tokenInfo.Token}&" +
																			$"imageUrl={HttpUtility.UrlEncode(imageUrl)}&" +
																			$"name=welcomecard&" +
																			$"path={VelocitySectionWelcomeCards}");
		}
	}
}
