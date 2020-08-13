using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Account;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AdminToolSSOBL : BaseBL, IAdminToolSSOBL
	{
		private readonly IAdminToolSSODAL _adminToolSsoDal;

		private readonly IApplicationUserProvider _applicationUserProvider;

		public AdminToolSSOBL(IAdminToolSSODAL adminToolSsoDal, IApplicationUserProvider applicationUserProvider)
		{
			_adminToolSsoDal = adminToolSsoDal;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<string> GetSSORedirectUrlForRealEstateListingsAsync(string adminV4SsoUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = "provider=velocity&" +
			                  "action=getToken&" +
			                  "section=realestate.listings&" +
			                  $"username={user.Email}&" +
			                  $"idAccount={(user.IdAccount == 0 ? 1 : user.IdAccount)}&" +
			                  $"idAccountGroup={user.IdAccountGroup}&" +
			                  $"idAgent={user.CurrentContext?.IdAgent ?? string.Empty}&" +
			                  $"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"{adminV4SsoUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSsoDal.GetTokenInfo(url);

			return $"{tokenInfo.BaseUrl}/realestate-listings?&" +
			       "SSO=true&" +
			       "SSOProvider=velocity&" +
			       $"SSOToken={tokenInfo.Token}";
		}

		public async Task<string> GetSSORedirectUrlForHomepageCarouselAsync(string adminV4SsoUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = "provider=velocity&" +
			                  "action=getToken&" +
			                  "section=paw.templates&" +
			                  $"username={user.Email}&" +
			                  $"email={user.Email}&" +
			                  $"idAgent={user.CurrentContext?.IdAgent ?? string.Empty}&" +
			                  $"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"{adminV4SsoUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSsoDal.GetTokenInfo(url);

			return $"{tokenInfo.BaseUrl}/paw-manage-homepage-carousel?&" +
			       "SSO=true&" +
			       "SSOProvider=velocity&" +
			       $"SSOToken={tokenInfo.Token}";
		}
	}
}