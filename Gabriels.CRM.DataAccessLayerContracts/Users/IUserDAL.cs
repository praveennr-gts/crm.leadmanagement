using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Users
{
	[Intercept(InterceptorService.Security)]
	public interface IUserDAL
	{
		Task<IEnumerable<PaymentInfo>> GetAppUserRecurringPaymentsAsync(int idAppUser);

		Task<IEnumerable<PaymentInfo>> GetMyActiveSubscriptionsAsync(int idAppUser);

		Task<ApplicationUserInfo> RegisterCityHomesUserAsync(int idAccountGroup, int idAccount, string idAgent, string name, string email, string password, string phone);

		Task<int> SetCityHomesUserActiveAsync(int idAppUser, string packageType);

		Task<int> CheckAppUserIsActive(int idAppUser);

		Task<int> MarkPrimaryEmailAsVerified(int idAppUserContext);
	}
}
