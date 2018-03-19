using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;

namespace Gabriels.CRM.BusinessLayer.Account
{
	public interface IAccountBL
	{
		Task<ApplicationUser> GetApplicationUserInfoAsync(string email, string password, string token);

		Task<Website> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);
	}
}
