using System;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountBL
	{
		Task<ApplicationUser> GetApplicationUserInfoByTokenAsync(string token);
		
		Task<ApplicationUser> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password);

		Task<ApplicationUser> GetApplicationUserInfoByIdAppUserAsync(int idAppUser);

		Task<Website> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<Agent> GetAgentInfoByAuthenticationTokenAsync(string token);

		Task<Agent> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing);

		bool IsAccountDataMatchedByCurrentContext(int idAccountGroup, int idAccount, string idAgents);

		Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext);

		Task<bool> CanLoginAsAsync(int idAppUser);

		Task<SalesPipeline> GetSalesPipelineInfoAsync(DateTime startDate, DateTime endDate);

		Task<RentalsPipeline> GetRentalsPipelineInfoAsync(DateTime startDate, DateTime endDate);
	}
}
