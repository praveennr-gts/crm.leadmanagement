using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayer.Account
{
	public interface IAccountDAL
	{
		Task<ApplicationUserInfo> GetApplicationUserInfo(string email, string password, string token);

		Task<WebsiteInfo> GetAccountWebsiteInfo(int idAccountGroup, int idAccount);

		Task<AgentInfo> GetAgentInfoByAuthenticationToken(string token);
	}
}
