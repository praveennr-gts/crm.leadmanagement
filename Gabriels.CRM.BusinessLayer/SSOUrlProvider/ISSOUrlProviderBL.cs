using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.SSOUrlProvider;

namespace Gabriels.CRM.BusinessLayer.SSOUrlProvider
{
	public interface ISSOUrlProviderBL
	{
		string GetListHubRedirectUrl(SSOCredentials ssoCredentials);
		string GetOlrRedirectUrl(SSOCredentials ssoCredentials, string jsonWebToken);
		string GetCloudCmaRedirectUrl(SSOCredentials ssoCredentials);
		Task<string> GetAgentCmsWebsiteUrlAsync();
	}
}
