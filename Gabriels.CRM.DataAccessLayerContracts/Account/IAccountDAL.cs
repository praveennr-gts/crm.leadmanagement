using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayerContracts.Account
{
	public interface IAccountDAL
	{
		Task<ApplicationUserInfo> GetApplicationUserInfoAsync(string email, string password, string token);

		Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<AgentInfo> GetAgentInfoByAuthenticationTokenAsync(string token);
	}
}
