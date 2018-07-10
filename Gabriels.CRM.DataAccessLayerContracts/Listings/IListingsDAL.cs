using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingsDAL
	{
		Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);
        Task<AccountSummaryInfo> GetListingsSummaryAsync(string email, int idWebsite);
        Task<MarketPulseDataInfo> GetMarketPulseDataAsync(string addrZip, int idWebsite);
    }
}
