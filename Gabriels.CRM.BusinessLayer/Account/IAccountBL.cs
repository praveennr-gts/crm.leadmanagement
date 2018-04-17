using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountBL
	{
		Task<ApplicationUser> GetApplicationUserInfoAsync(string email, string password, string token);

		Task<Website> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		bool IsAccountDataMatchedByCurrentContext(int idAccountGroup, int idAccount, string idAgents);
	}
}
