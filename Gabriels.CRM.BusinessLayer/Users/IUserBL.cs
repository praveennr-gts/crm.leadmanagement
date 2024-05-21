using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Users
{
	[Intercept(InterceptorService.Security)]
	public interface IUserBL
	{
		Task<IEnumerable<Payment>> GetAppUserRecurringPaymentsAsync();

		Task<IEnumerable<Payment>> GetMyActiveSubscriptionsAsync();

		Task<ApplicationUser> RegisterCityHomesUserAsync(string name, string email, string password, string phone, IList<ServiceArea> serviceAreas);

		Task<bool> SetCityHomesUserActiveAsync(int idAppUser, string packageType);

		Task<bool> CheckAppUserIsActive(int idAppUser);

		Task<bool> MarkPrimaryEmailAsVerified(int idAppUserContext);

		Task<bool> IsDisplayFeedbackModelByProductAsync(int idProduct);

        Task<bool> SaveFeedbackAsync(int idProduct, int rating, string comment, string idListing);
    }
}
