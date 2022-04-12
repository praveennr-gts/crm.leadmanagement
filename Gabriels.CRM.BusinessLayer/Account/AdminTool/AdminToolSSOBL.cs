using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Account.AdminTool;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account.AdminTool
{
	public class AdminToolSSOBL : BaseBL, IAdminToolSSOBL
	{
		private readonly IAdminToolSSODAL _adminToolSSODAL;

		private readonly IApplicationUserProvider _applicationUserProvider;

		public AdminToolSSOBL(IAdminToolSSODAL adminToolSSODAL, IApplicationUserProvider applicationUserProvider)
		{
			_adminToolSSODAL = adminToolSSODAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<string> GetSSORedirectUrlForRealEstateListingsAsync(string adminV4SSOUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = $"provider=velocity&" +
							$"action=getToken&" +
							$"section=realestate.listings&" +
							$"username={user.Email}&" +
							$"idAccount={(user.CurrentContext.IdAccount == 0 ? 1 : user.CurrentContext.IdAccount)}&" +
							$"idAccountGroup={user.CurrentContext.IdAccountGroup}&" +
							$"idAgent={user.CurrentContext.IdAgent}&" +
							$"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"{adminV4SSOUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSSODAL.GetTokenInfo(url);

			return $"{tokenInfo.BaseUrl}/realestate-listings?&" +
				$"SSO=true&" +
				$"SSOProvider=velocity&" +
				$"SSOToken={tokenInfo.Token}";
		}

		public async Task<string> GetSSORedirectUrlForHomepageCarouselAsync(string adminV4SSOUrl)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var queryString = $"provider=velocity&" +
							$"action=getToken&" +
							$"section=paw.templates&" +
							$"username={user.Email}&" +
							$"email={user.Email}&" +
							$"idAgent={user.CurrentContext.IdAgent}&" +
							$"idWebsite={user.Website.ClientIdWebsite}";

			var url = $"{adminV4SSOUrl}/SSOProvider.ashx?{queryString}";

			var tokenInfo = await _adminToolSSODAL.GetTokenInfo(url);

			return $"{tokenInfo.BaseUrl}/paw-manage-homepage-carousel?&" +
				$"SSO=true&" +
				$"SSOProvider=velocity&" +
				$"SSOToken={tokenInfo.Token}";
		}
	}
}
