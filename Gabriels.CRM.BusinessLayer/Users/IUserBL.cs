using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Users;

namespace Gabriels.CRM.BusinessLayer.Users
{
	public interface IUserBL
	{
		Task<string> GetTempAuthenticationTokenAsync(int idAppUserPassed);
		Task<IDictionary<string, object>> GetRenderContextAsync();
		Task<SsoCredentials> GetSsoLoginCredentialsAsync(SsoProvider ssoProvider);
		string GetListHubRedirectUrl(SsoCredentials ssoCredentials);
		string GetOlrRedirectUrl(SsoCredentials ssoCredentials, string jsonWebToken);
		string GetCloudCmaRedirectUrl(SsoCredentials ssoCredentials);
		Task<string> GetAgentCmsWebsiteUrlAsync();
	}
}
