using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Account;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public class AdminToolSSOBL : BaseBL, IAdminToolSSOBL
	{
		private readonly IAdminToolSSODAL _adminToolSSODAL;

		private readonly IApplicationUserProvider _applicationUserProvider;

		public const string VelocitySectionListings = "realestate.listings";
		public const string VelocitySectionPawTemplates = "paw.templates";

		public AdminToolSSOBL(IAdminToolSSODAL adminToolSSODAL, IApplicationUserProvider applicationUserProvider)
		{
			_adminToolSSODAL = adminToolSSODAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<string> GetSSORedirectUrlForRealestateListingsAsync(string adminV4SSOUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = $"provider=velocity&" +
							$"action=getToken&" +
							$"section={VelocitySectionListings}&" +
							$"username={user.Email}&" +
							$"idAccount={(user.IdAccount == 0 ? 1 : user.IdAccount)}&" +
							$"idAccountGroup={user.IdAccountGroup}&" +
							$"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"http://{adminV4SSOUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSSODAL.GetTokenInfo(url);

			return $"{tokenInfo.BaseUrl}/realestate-listings?" +
				$"SSO=true&" +
				$"SSOProvider=velocity&" +
				$"SSOToken={tokenInfo.Token}";
		}

		public async Task<string> GetSSORedirectUrlForHomepageCarouselAsync(string adminV4SSOUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = $"provider=velocity&" +
							$"action=getToken&" +
							$"section={VelocitySectionPawTemplates}&" +
							$"username={user.Email}&" +
							$"email={user.Email}&" +
							$"idAgent={user.IdUser}&" +
							$"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"http://{adminV4SSOUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSSODAL.GetTokenInfo(url);

			return $"{tokenInfo.BaseUrl}/paw-manage-homepage-carousel?" +
				$"SSO=true&" +
				$"SSOProvider=velocity&" +
				$"SSOToken={tokenInfo.Token}";
		}
	}
}
