using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationUser = Gabriels.CRM.BusinessLayer.Entities.Account.ApplicationUser;

namespace Gabriels.CRM.BusinessLayer.Account.AdminTool
{
	[Intercept(InterceptorService.Security)]
	public interface IAdminToolBL
	{
		Task<Agent> CreateUserWithAffinityApi(string adminApiUrl, ApplicationUser appUser);

		Task<Agent> TryGetUserFromAffinityApi(string adminApiUrl, string email);
		Task<List<Country>> GetCountriesFromAffinityApi(string adminApiUrl);
	}
}
