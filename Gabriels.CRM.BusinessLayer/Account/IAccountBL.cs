using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public interface IAccountBL
	{
		Task<ApplicationUser> GetApplicationUserInfo(string email, string password, string token);

		Task<Website> GetAccountWebsiteInfo(int idAccountGroup, int idAccount);
	}
}
