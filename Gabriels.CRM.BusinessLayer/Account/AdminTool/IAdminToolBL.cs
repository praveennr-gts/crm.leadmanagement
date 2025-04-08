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
		Task<Agent> CreateUserInAffinityAsync(string adminApiUrl, ApplicationUser appUser);		

		Task<Agent> TryGetUserFromAffinityAsync(string adminApiUrl, string email);

		Task<PremiumAgentWebsite> GetPremiumAgentWebsiteFromAffinityAsync(string adminApiUrl,
			int idAccountGroup, string idAgent);

		Task<NavigationLinks[]> GetDefaultNavigationDataLinksFromAffinityAsync(string adminApiUrl,
			int idAccountGroup, string idAgent);

		Task<List<Country>> GetCountriesFromAffinityAsync(string adminApiUrl);

		Task<string> GetMlsApprovalStatusAsync(string adminApiUrl, int idWebsite, int idMls);
	}
}
