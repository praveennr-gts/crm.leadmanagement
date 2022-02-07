using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;
using ApplicationUser = Gabriels.CRM.BusinessLayer.Entities.Account.ApplicationUser;

namespace Gabriels.CRM.BusinessLayer.Account.AdminTool
{
	[Intercept(InterceptorService.Security)]
	public interface IAdminToolBL
	{
		Task<string> CreateUserWithAffinityApi(string adminAPIUrl, ApplicationUser appUser);
		Task<Agent> TryGetUserFromAffinityApi(string adminAPIUrl, string email);
	}
}