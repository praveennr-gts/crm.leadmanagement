using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayerContracts.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountDAL
	{
		Task<ApplicationUserInfo> GetApplicationUserInfoAsync(string email, string password, string token);

		Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<AgentInfo> GetAgentInfoByAuthenticationTokenAsync(string token);
	}
}
