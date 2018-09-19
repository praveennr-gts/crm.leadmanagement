using System;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;

namespace Gabriels.CRM.DataAccessLayerContracts.Account
{
	[Intercept(InterceptorService.Security)]
	public interface IAccountDAL
	{
		Task<ApplicationUserInfo> GetApplicationUserInfoByTokenAsync(string token);

		Task<ApplicationUserInfo> GetApplicationUserInfoByUsernameAndPasswordAsync(string email, string password);

		Task<ApplicationUserInfo> GetApplicationUserInfoByIdAppUserAsync(int idAppUser);

		Task<WebsiteInfo> GetAccountWebsiteInfoAsync(int idAccountGroup, int idAccount);

		Task<AgentInfo> GetAgentInfoByAuthenticationTokenAsync(string token);

		Task<AgentInfo> GetAgentInfoByIdListingAndIdAppUserAsync(string idListing, int idAppUser);

		Task UpdateApplicationUserInfoContextAsync(int idAppUser, int idAppUserContext);

		Task<bool> CanLoginAsAsync(int currentIdAppUser, int idAppUser);

		Task<SalesPipelineInfo> GetSalesPipelineInfoAsync(int idAppUserContext, DateTime startDate, DateTime endDate);

		Task<RentalsPipelineInfo> GetRentalsPipelineInfoAsync(int idAppUserContext, DateTime startDate, DateTime endDate);
	}
}
