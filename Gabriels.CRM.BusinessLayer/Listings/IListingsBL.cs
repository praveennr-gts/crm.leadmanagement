using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsBL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);
        Task<BusinessLayer.Entities.Listings.AccountSummary> GetAccountSummaryAsync(string email);
        Task<BusinessLayer.Entities.Listings.MarketPulseData> GetMarketPulseDataAsync(string addrZip);
    }
}